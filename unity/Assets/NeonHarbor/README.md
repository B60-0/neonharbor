# Unity Assets

Unity-facing scripts, prefabs, scenes, and ScriptableObject adapters should live under this folder once a Unity project is initialized.

Keep shared contracts in `src/NeonHarbor.Core` and bridge them into Unity through thin adapters so gameplay logic remains testable outside the editor.
