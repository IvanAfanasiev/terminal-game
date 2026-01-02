using Terminal.Gui;

class InfoPanelView : BaseView
{
    private readonly Player player;

    public InfoPanelView(Player player)
    {
        this.player = player;
        Height = 2;
        Width = Dim.Fill();
    }

    public override void Redraw(Rect bounds)
    {
        // ░▒▓█
        float progress = player.currentReloadTime / player.reloadTime;
        int barLength = 35;
        int filledLength = (int)(progress * barLength);
        int emptyLength = barLength - filledLength;
        string progressBar = new string('█', filledLength) + new string('░', emptyLength);
        Driver.SetAttribute(ColorScheme.Normal);

        Move(0, 0);
        Driver.AddStr(
            $"Position: {player.GetPosition()}  " +
            $"Speed: {player.speed}  " +
            $"Health: {player.health}"
        );

        if (progress < 1)
            SetColor(ConsoleColor.Red);
        else
            SetColor(ConsoleColor.Green);
        Move(0, 1);
        Driver.AddStr($"[{progressBar}]");
    }
}
