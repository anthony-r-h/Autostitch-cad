using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Bricscad.ApplicationServices;
using Teigha.DatabaseServices;
using Teigha.Runtime;

[assembly: ExtensionApplication(typeof(Autostitch.EditEvents))]
[assembly: CommandClass(typeof(Autostitch.EditEvents))]
[assembly: System.Reflection.AssemblyVersion("1.4.0.0")]

namespace Autostitch
{
    // Native callbacks join the triggering edit's Undo operation. Geometry,
    // persistence, and editing remain in the existing LISP implementation.
    public sealed class EditEvents : IExtensionApplication
    {
        private sealed class EditState
        {
            public readonly HashSet<ObjectId> Changed = new HashSet<ObjectId>();
            public int Depth;
            public bool Tracking;
            public bool BlockConversion;
            public readonly Dictionary<ObjectId, ObjectId> Clones = new Dictionary<ObjectId, ObjectId>();
        }
        private static readonly Dictionary<Document, EditState> Enabled = new Dictionary<Document, EditState>();
        private static readonly HashSet<string> History = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "U", "UNDO", "REDO", "MREDO"
        };
        private static bool syncing;

        public void Initialize()
        {
            Application.DocumentManager.DocumentToBeDestroyed += Closing;
        }

        public void Terminate()
        {
            Application.DocumentManager.DocumentToBeDestroyed -= Closing;
            foreach (Document document in new List<Document>(Enabled.Keys)) Detach(document);
        }

        [CommandMethod("ASTENABLEEVENTSV3", CommandFlags.NoUndoMarker | CommandFlags.NoHistory)]
        public static void Enable()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            // A loaded .NET DLL cannot be unloaded. On a live upgrade, detach the
            // previous bridge from this document before enabling the new one.
            foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly == typeof(EditEvents).Assembly) continue;
                Type legacy = assembly.GetType(typeof(EditEvents).FullName, false);
                if (legacy == null) continue;
                System.Reflection.MethodInfo detach = legacy.GetMethod("Detach",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                if (detach != null) detach.Invoke(null, new object[] { document });
            }
            if (!Enabled.ContainsKey(document))
            {
                Enabled.Add(document, new EditState());
                document.CommandWillStart += Starting;
                document.CommandEnded += Edited;
                document.CommandCancelled += Edited;
                document.CommandFailed += Edited;
                document.Database.ObjectModified += Modified;
                document.Database.ObjectAppended += Modified;
                document.Database.ObjectErased += Erased;
                document.Database.BeginDeepCloneTranslation += Cloning;
            }
            // Native commands are available in drawings opened before NETLOAD;
            // V22's managed LispFunction bindings are not reliably available there.
            using (ResultBuffer call = new ResultBuffer(new TypedValue(5005, "ast:events-ready"),
                new TypedValue(5005, document.Name)))
            using (ResultBuffer result = Bricscad.Global.Editor.Invoke(call)) { }
        }

        private static void Closing(object sender, DocumentCollectionEventArgs arguments)
        {
            Detach(arguments.Document);
        }

        private static void Detach(Document document)
        {
            if (!Enabled.Remove(document)) return;
            document.CommandWillStart -= Starting;
            document.CommandEnded -= Edited;
            document.CommandCancelled -= Edited;
            document.CommandFailed -= Edited;
            document.Database.ObjectModified -= Modified;
            document.Database.ObjectAppended -= Modified;
            document.Database.ObjectErased -= Erased;
            document.Database.BeginDeepCloneTranslation -= Cloning;
        }

        private static void Starting(object sender, CommandEventArgs arguments)
        {
            EditState state;
            if (syncing || !Enabled.TryGetValue((Document)sender, out state)) return;
            if (state.Depth++ != 0) return;
            state.Changed.Clear();
            state.Clones.Clear();
            string name = arguments.GlobalCommandName;
            state.BlockConversion = name.Equals("BLOCK", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("-BLOCK", StringComparison.OrdinalIgnoreCase);
            // Palette actions already update helpers in their own transactions.
            // All other commands are filtered by the objects they actually change.
            state.Tracking = !History.Contains(name) && !name.StartsWith("ASTUI", StringComparison.OrdinalIgnoreCase) &&
                !name.Equals("AUTOSTITCH", StringComparison.OrdinalIgnoreCase) &&
                !name.Equals("ASTENABLEEVENTSV3", StringComparison.OrdinalIgnoreCase);
        }

        private static void Cloning(object sender, IdMappingEventArgs arguments)
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            EditState state;
            if (syncing || document == null || (Database)sender != document.Database ||
                !Enabled.TryGetValue(document, out state) || !state.BlockConversion || !state.Tracking) return;
            foreach (IdPair pair in arguments.IdMapping)
                if (pair.IsCloned && !pair.Key.IsNull && !pair.Value.IsNull)
                    state.Clones[pair.Key] = pair.Value;
        }

        private static void Modified(object sender, ObjectEventArgs arguments) { Changed(arguments.DBObject); }
        private static void Erased(object sender, ObjectErasedEventArgs arguments) { Changed(arguments.DBObject); }

        private static void Changed(DBObject value)
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            EditState state;
            if (syncing || document == null || value.Database != document.Database ||
                !Enabled.TryGetValue(document, out state) || !state.Tracking) return;
            if (!value.ObjectId.IsNull) state.Changed.Add(value.ObjectId);
            // Keep the owner as well: a removed block child or Xrecord may no longer open.
            if (!value.OwnerId.IsNull) state.Changed.Add(value.OwnerId);
        }

        private static DBObject Read(Transaction transaction, ObjectId id)
        {
            return id.IsNull || !id.IsValid ? null : transaction.GetObject(id, OpenMode.ForRead, true);
        }

        private static void Candidates(Transaction transaction, ObjectId id, HashSet<ObjectId> visited,
            HashSet<ObjectId> candidates, HashSet<ObjectId> content)
        {
            if (!visited.Add(id)) return;
            DBObject value = Read(transaction, id);
            if (value == null) return;
            BlockTableRecord block = value as BlockTableRecord;
            if (block != null)
            {
                if (!block.IsLayout && !block.IsErased)
                    foreach (ObjectId reference in block.GetBlockReferenceIds(true, false))
                    {
                        candidates.Add(reference);
                        content.Add(reference);
                    }
                return;
            }
            if (value is Entity) candidates.Add(id);
            if (value is Entity || value is Xrecord || value is DBDictionary)
                Candidates(transaction, value.OwnerId, visited, candidates, content);
        }

        private static void Related(Transaction transaction, ObjectId id, HashSet<ObjectId> visited,
            HashSet<ObjectId> affected)
        {
            if (!visited.Add(id)) return;
            Entity entity = Read(transaction, id) as Entity;
            if (entity == null || entity.ExtensionDictionary.IsNull) return;
            DBDictionary dictionary = Read(transaction, entity.ExtensionDictionary) as DBDictionary;
            if (dictionary == null) return;
            // Persisted ownership is the registry. It survives COPY and Undo without
            // a second, potentially stale in-memory membership index or a layer scan.
            foreach (string key in new[] { "AUTOSTITCH_V1", "AUTOSTITCH_UI_V1", "AUTOSTITCH_MATCH_V1" })
            {
                if (!dictionary.Contains(key)) continue;
                affected.Add(id);
                Xrecord record = Read(transaction, dictionary.GetAt(key)) as Xrecord;
                if (record == null) continue;
                using (ResultBuffer data = record.Data)
                {
                    if (data == null) continue;
                    foreach (TypedValue item in data)
                        if (item.TypeCode >= 331 && item.TypeCode <= 335 && item.Value is ObjectId)
                            Related(transaction, (ObjectId)item.Value, visited, affected);
                }
            }
        }

        private static string Handles(HashSet<ObjectId> ids)
        {
            List<string> handles = new List<string>();
            foreach (ObjectId id in ids) handles.Add("\"" + id.Handle.ToString() + "\"");
            return "(" + string.Join(" ", handles.ToArray()) + ")";
        }

        private static void PreserveBlockLinks(Transaction transaction, Dictionary<ObjectId, ObjectId> clones,
            HashSet<ObjectId> changed)
        {
            Dictionary<ObjectId, ObjectId> replacements = new Dictionary<ObjectId, ObjectId>();
            Dictionary<string, string> handles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<ObjectId, ObjectId> pair in clones)
            {
                Entity original = Read(transaction, pair.Key) as Entity;
                Entity replacement = Read(transaction, pair.Value) as Entity;
                // Retained originals represent copies, not moves into a definition.
                if (original == null || !original.IsErased || replacement == null || replacement.IsErased) continue;
                replacements.Add(pair.Key, pair.Value);
                handles.Add(pair.Key.Handle.ToString(), pair.Value.Handle.ToString());
            }
            if (replacements.Count == 0) return;
            HashSet<ObjectId> affected = new HashSet<ObjectId>();
            HashSet<ObjectId> visited = new HashSet<ObjectId>();
            foreach (ObjectId original in replacements.Keys) Related(transaction, original, visited, affected);
            foreach (ObjectId original in affected)
            {
                ObjectId destination;
                if (!replacements.TryGetValue(original, out destination)) destination = original;
                Entity source = Read(transaction, original) as Entity;
                Entity target = Read(transaction, destination) as Entity;
                if (target == null || target.IsErased) continue;
                DBDictionary sourceDictionary = Read(transaction, source.ExtensionDictionary) as DBDictionary;
                DBDictionary targetDictionary = Read(transaction, target.ExtensionDictionary) as DBDictionary;
                foreach (string key in new[] { "AUTOSTITCH_V1", "AUTOSTITCH_UI_V1", "AUTOSTITCH_MATCH_V1" })
                {
                    if (!sourceDictionary.Contains(key)) continue;
                    if (targetDictionary == null || !targetDictionary.Contains(key))
                        throw new InvalidOperationException("Block conversion did not preserve the guide settings. Undo the block creation and try again.");
                    Xrecord sourceRecord = (Xrecord)Read(transaction, sourceDictionary.GetAt(key));
                    Xrecord targetRecord = (Xrecord)Read(transaction, targetDictionary.GetAt(key));
                    using (ResultBuffer data = sourceRecord.Data)
                    {
                        if (data == null) continue;
                        List<TypedValue> values = new List<TypedValue>();
                        StringBuilder text = new StringBuilder();
                        foreach (TypedValue value in data)
                        {
                            if (value.TypeCode == 1) { text.Append((string)value.Value); continue; }
                            ObjectId mapped;
                            if (value.TypeCode >= 331 && value.TypeCode <= 335 && value.Value is ObjectId &&
                                replacements.TryGetValue((ObjectId)value.Value, out mapped))
                                values.Add(new TypedValue(value.TypeCode, mapped));
                            else values.Add(value);
                        }
                        // These scalar identities are deliberately not translated by DWG cloning.
                        string updated = Regex.Replace(text.ToString(),
                            @"\((IDENTITY|STITCH-OWNER|OUTPUT-IDENTITY) \. ""([0-9A-F]+)""\)",
                            delegate(Match match) {
                                string handle;
                                return handles.TryGetValue(match.Groups[2].Value, out handle)
                                    ? "(" + match.Groups[1].Value + " . \"" + handle + "\")" : match.Value;
                            });
                        for (int offset = 0; offset < updated.Length; offset += 240)
                            values.Add(new TypedValue(1, updated.Substring(offset, Math.Min(240, updated.Length - offset))));
                        targetRecord.UpgradeOpen();
                        using (ResultBuffer rewritten = new ResultBuffer(values.ToArray())) targetRecord.Data = rewritten;
                    }
                }
                changed.Add(destination);
            }
        }

        private static void Edited(object sender, CommandEventArgs arguments)
        {
            Document document = sender as Document;
            EditState state;
            bool history = History.Contains(arguments.GlobalCommandName);
            if (syncing || document == null || !Enabled.TryGetValue(document, out state)) return;
            if (state.Depth > 0) state.Depth--;
            if (state.Depth != 0) return;
            bool tracking = state.Tracking;
            state.Tracking = false;
            HashSet<ObjectId> changed = new HashSet<ObjectId>(state.Changed);
            Dictionary<ObjectId, ObjectId> clones = new Dictionary<ObjectId, ObjectId>(state.Clones);
            state.Changed.Clear();
            state.Clones.Clear();
            if ((!history && !tracking) || document != Application.DocumentManager.MdiActiveDocument) return;
            syncing = true;
            try
            {
                // A LISP action can issue native UNDO Begin/End while saving inputs.
                // Re-entering its interpreter here can corrupt the active evaluation.
                if ((Convert.ToInt32(Application.GetSystemVariable("CMDACTIVE")) & 32) != 0) return;
                // History notifications may refresh controls only. Even opening a
                // database transaction here can invalidate native Redo.
                if (history)
                {
                    using (ResultBuffer call = new ResultBuffer(new TypedValue(5005, "ast:markers-history-refresh")))
                    using (ResultBuffer result = Bricscad.Global.Editor.Invoke(call)) { }
                    return;
                }
                if (changed.Count == 0) return;
                using (Transaction transaction = document.Database.TransactionManager.StartTransaction())
                {
                    PreserveBlockLinks(transaction, clones, changed);
                    HashSet<ObjectId> candidates = new HashSet<ObjectId>();
                    HashSet<ObjectId> content = new HashSet<ObjectId>();
                    HashSet<ObjectId> visited = new HashSet<ObjectId>();
                    foreach (ObjectId id in changed) Candidates(transaction, id, visited, candidates, content);
                    HashSet<ObjectId> affected = new HashSet<ObjectId>();
                    visited.Clear();
                    foreach (ObjectId id in candidates) Related(transaction, id, visited, affected);
                    if (affected.Count == 0) return;
                    content.IntersectWith(affected);
                    using (ResultBuffer call = new ResultBuffer(new TypedValue(5005, "ast:markers-native-changed"),
                        new TypedValue(5005, Handles(affected)), new TypedValue(5005, Handles(content))))
                    using (ResultBuffer result = Bricscad.Global.Editor.Invoke(call))
                    {
                        TypedValue[] values = result == null ? new TypedValue[0] : result.AsArray();
                        if (values.Length == 1 && values[0].TypeCode == 5021) transaction.Commit();
                        else
                        {
                            string message = values.Length == 1 && values[0].Value is string
                                ? (string)values[0].Value : "The editing-marker update did not complete.";
                            document.Editor.WriteMessage("\nAutostitch: " + message + " Select the stitch line to refresh its markers.");
                        }
                    }
                }
            }
            catch (System.Exception error)
            {
                document.Editor.WriteMessage("\nAutostitch: " + error.Message + " Select the stitch line to refresh its markers.");
            }
            finally { syncing = false; }
        }
    }
}
