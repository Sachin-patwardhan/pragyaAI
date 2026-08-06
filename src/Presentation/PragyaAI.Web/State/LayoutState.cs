using System;

namespace PragyaAI.Web.State;

public sealed class LayoutState
{
    public bool DrawerOpen { get; private set; } = true;

    public event Action? OnChange;

    public void ToggleDrawer()
    {
        DrawerOpen = !DrawerOpen;
        NotifyStateChanged();
    }

    public void OpenDrawer()
    {
        if (!DrawerOpen)
        {
            DrawerOpen = true;
            NotifyStateChanged();
        }
    }

    public void CloseDrawer()
    {
        if (DrawerOpen)
        {
            DrawerOpen = false;
            NotifyStateChanged();
        }
    }

    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }
}