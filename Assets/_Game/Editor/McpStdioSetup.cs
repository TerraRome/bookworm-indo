using MCPForUnity.Editor.Services;
using UnityEditor;

// One-time: switch MCP for Unity to stdio so the bridge auto-starts and Claude Code launches the server itself.
[InitializeOnLoad]
static class McpStdioSetup
{
    static McpStdioSetup()
    {
        if (!EditorConfigurationCache.Instance.UseHttpTransport) return;
        EditorConfigurationCache.Instance.SetUseHttpTransport(false);
        EditorUtility.RequestScriptReload();
    }
}
