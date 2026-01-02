using System.Numerics;
using Terminal.Gui;
enum Direction { Up, Down, Left, Right, OnPlace }

class GameManager
{
    Player _player;
    GameField _gameField;

    BaseView info;
    BaseView gameView;

    Direction activeDirection = Direction.OnPlace;
    TimeSpan renderInterval = TimeSpan.FromMilliseconds(100);
    public GameManager()
    {
        Application.Init();
        _gameField = new GameField(20, 10);
        _player = new Player("player", new ObjectSkin('☺', ConsoleColor.Cyan));
        info = new InfoPanelView(_player)
        {
            X = 0,
            Y = 0
        };
        gameView = new GameFieldView(_gameField, _player)
        {
            X = 0,
            Y = info.Frame.Height
        };
        MonitorKeyPress();
        Application.Top.Add(info, gameView);
    }
    public void StartGame()
    {
        Application.MainLoop.AddTimeout(
            renderInterval,
            _ =>
            {
                _player.RestoreStamina(renderInterval);
                if (_player.CanMove() && activeDirection != Direction.OnPlace)
                {
                    Vector2 playerPosition = _player.GetPosition();
                    if (playerPosition.X > 0 && activeDirection == Direction.Left ||
                        playerPosition.X < _gameField.width - 1 && activeDirection == Direction.Right ||
                        playerPosition.Y > 0 && activeDirection == Direction.Up ||
                        playerPosition.Y < _gameField.height - 1 && activeDirection == Direction.Down)
                    {
                        _player.MoveTo(activeDirection);
                        _gameField.CheckInteraction(_player);
                    }
                }
                activeDirection = Direction.OnPlace;

                info.SetNeedsDisplay();
                gameView.SetNeedsDisplay();
                return true;
            }
        );
        Application.Driver.SetCursorVisibility(CursorVisibility.Invisible);
        Application.Run();
    }

    private void MonitorKeyPress()
    {
        gameView.KeyPress += e =>
        {
            switch (e.KeyEvent.Key)
            {
                case Key.CursorUp: activeDirection = Direction.Up; break;
                case Key.CursorDown: activeDirection = Direction.Down; break;
                case Key.CursorLeft: activeDirection = Direction.Left; break;
                case Key.CursorRight: activeDirection = Direction.Right; break;
                case Key.Esc: 
                    Application.RequestStop();
                    Console.Clear();
                    break;
            }

            e.Handled = true;
        };
    }

}