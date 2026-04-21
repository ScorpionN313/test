using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ChessGame
{
    public partial class MainWindow : Window
    {
        private ChessBoard _board;
        private Grid _chessGrid;
        private Rectangle? _selectedPiece;
        private int _selectedRow = -1;
        private int _selectedCol = -1;
        private Difficulty _currentDifficulty = Difficulty.Leguma;

        public MainWindow()
        {
            InitializeComponent();
            Title = "Șah - Joc împotriva Botului";
            Width = 600;
            Height = 700;

            var mainPanel = new StackPanel();

            // Titlu
            var titleText = new TextBlock
            {
                Text = "ȘAH",
                FontSize = 32,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10)
            };
            mainPanel.Children.Add(titleText);

            // Selector dificultate
            var difficultyPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(10) };
            var difficultyLabel = new TextBlock { Text = "Dificultate: ", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            var difficultyCombo = new ComboBox { Width = 250 };
            
            difficultyCombo.Items.Add("Sunt legumă nu știu să joc");
            difficultyCombo.Items.Add("Hai bossule că știu oleacă");
            difficultyCombo.Items.Add("Jucam cu tata când eram mic");
            difficultyCombo.Items.Add("Sunt zeu să moară mama");
            difficultyCombo.SelectedIndex = 0;
            difficultyCombo.SelectionChanged += (s, e) =>
            {
                _currentDifficulty = (Difficulty)difficultyCombo.SelectedIndex;
                ResetGame();
            };
            
            difficultyPanel.Children.Add(difficultyLabel);
            difficultyPanel.Children.Add(difficultyCombo);
            mainPanel.Children.Add(difficultyPanel);

            // Status
            var statusText = new TextBlock
            {
                Name = "StatusText",
                Text = "Mută albul!",
                FontSize = 18,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10),
                Tag = "StatusText"
            };
            mainPanel.Children.Add(statusText);

            // Tabla de șah
            _chessGrid = new Grid
            {
                Width = 480,
                Height = 480,
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            for (int i = 0; i < 8; i++)
            {
                _chessGrid.ColumnDefinitions.Add(new ColumnDefinition());
                _chessGrid.RowDefinitions.Add(new RowDefinition());
            }

            _board = new ChessBoard();
            DrawBoard();

            _chessGrid.MouseLeftButtonDown += ChessGrid_MouseLeftButtonDown;
            mainPanel.Children.Add(_chessGrid);

            // Buton reset
            var resetButton = new Button
            {
                Content = "Resetare Joc",
                Width = 150,
                Height = 40,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10)
            };
            resetButton.Click += (s, e) => ResetGame();
            mainPanel.Children.Add(resetButton);

            Content = mainPanel;
        }

        private void DrawBoard()
        {
            _chessGrid.Children.Clear();

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var square = new Rectangle
                    {
                        Fill = (row + col) % 2 == 0 ? Brushes.White : Brushes.Gray,
                        Tag = $"{row},{col}"
                    };

                    Grid.SetRow(square, row);
                    Grid.SetColumn(square, col);
                    _chessGrid.Children.Add(square);

                    var piece = _board.GetPiece(row, col);
                    if (piece != Piece.None)
                    {
                        var text = new TextBlock
                        {
                            Text = GetPieceSymbol(piece),
                            FontSize = 40,
                            FontWeight = FontWeights.Bold,
                            Foreground = IsWhitePiece(piece) ? Brushes.White : Brushes.Black,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center
                        };

                        if (IsWhitePiece(piece))
                        {
                            text.Effect = new System.Windows.Media.Effects.DropShadowEffect
                            {
                                Color = Colors.Black,
                                BlurRadius = 4,
                                ShadowDepth = 1
                            };
                        }

                        Grid.SetRow(text, row);
                        Grid.SetColumn(text, col);
                        _chessGrid.Children.Add(text);
                    }
                }
            }
        }

        private string GetPieceSymbol(Piece piece)
        {
            return piece switch
            {
                Piece.WhiteKing => "♔",
                Piece.WhiteQueen => "♕",
                Piece.WhiteRook => "♖",
                Piece.WhiteBishop => "♗",
                Piece.WhiteKnight => "♘",
                Piece.WhitePawn => "♙",
                Piece.BlackKing => "♚",
                Piece.BlackQueen => "♛",
                Piece.BlackRook => "♜",
                Piece.BlackBishop => "♝",
                Piece.BlackKnight => "♞",
                Piece.BlackPawn => "♟",
                _ => ""
            };
        }

        private bool IsWhitePiece(Piece piece)
        {
            return piece == Piece.WhiteKing || piece == Piece.WhiteQueen ||
                   piece == Piece.WhiteRook || piece == Piece.WhiteBishop ||
                   piece == Piece.WhiteKnight || piece == Piece.WhitePawn;
        }

        private void ChessGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_board.IsGameOver || _board.CurrentTurn == PieceColor.Black)
                return;

            var pos = e.GetPosition(_chessGrid);
            int col = (int)(pos.X / 60);
            int row = (int)(pos.Y / 60);

            if (row < 0 || row > 7 || col < 0 || col > 7)
                return;

            if (_selectedRow == -1)
            {
                var piece = _board.GetPiece(row, col);
                if (piece != Piece.None && IsWhitePiece(piece))
                {
                    _selectedRow = row;
                    _selectedCol = col;
                    HighlightSquare(row, col, Brushes.Yellow);
                }
            }
            else
            {
                if (_board.MakeMove(_selectedRow, _selectedCol, row, col))
                {
                    DrawBoard();
                    UpdateStatus();
                    
                    if (!_board.IsGameOver)
                    {
                        Dispatcher.InvokeAsync(() => MakeBotMove(), System.Windows.Threading.DispatcherPriority.Background);
                    }
                }
                ClearHighlights();
                _selectedRow = -1;
                _selectedCol = -1;
            }
        }

        private void HighlightSquare(int row, int col, Brush color)
        {
            ClearHighlights();
            foreach (var child in _chessGrid.Children)
            {
                if (child is Rectangle rect)
                {
                    int r = (int)Grid.GetRow(rect);
                    int c = (int)Grid.GetColumn(rect);
                    if (r == row && c == col)
                    {
                        rect.Fill = color;
                    }
                    else
                    {
                        rect.Fill = (r + c) % 2 == 0 ? Brushes.White : Brushes.Gray;
                    }
                }
            }
        }

        private void ClearHighlights()
        {
            foreach (var child in _chessGrid.Children)
            {
                if (child is Rectangle rect)
                {
                    int r = (int)Grid.GetRow(rect);
                    int c = (int)Grid.GetColumn(rect);
                    rect.Fill = (r + c) % 2 == 0 ? Brushes.White : Brushes.Gray;
                }
            }
        }

        private async void MakeBotMove()
        {
            if (_board.IsGameOver)
                return;

            await System.Threading.Tasks.Task.Delay(500);

            var move = _board.GetBestMove(_currentDifficulty);
            if (move.HasValue)
            {
                _board.MakeMove(move.Value.FromRow, move.Value.FromCol, move.Value.ToRow, move.Value.ToCol);
                DrawBoard();
                UpdateStatus();
            }
        }

        private void UpdateStatus()
        {
            var statusText = FindName("StatusText") as TextBlock;
            if (statusText != null)
            {
                if (_board.IsCheckmate)
                {
                    statusText.Text = _board.CurrentTurn == PieceColor.White ? "Șah mat! Negru câștigă!" : "Șah mat! Alb câștigă!";
                }
                else if (_board.IsStalemate)
                {
                    statusText.Text = "Pat! Remiză!";
                }
                else if (_board.IsInCheck)
                {
                    statusText.Text = $"Șah! {_board.CurrentTurn} la mutare";
                }
                else
                {
                    statusText.Text = _board.CurrentTurn == PieceColor.White ? "Mută albul!" : "Mută negrul!";
                }
            }
        }

        private void ResetGame()
        {
            _board = new ChessBoard();
            _selectedRow = -1;
            _selectedCol = -1;
            ClearHighlights();
            DrawBoard();
            UpdateStatus();
        }
    }
}
