using System.Threading.Tasks;
using Yarn.Unity;

public static class DialoguePause
{
    public static bool Active;

    [YarnCommand("pause")]
    public static async Task Pause(float seconds)
    {
        Active = true;
        try { await Task.Delay((int)(seconds * 1000)); }
        finally { Active = false; }
    }
}
