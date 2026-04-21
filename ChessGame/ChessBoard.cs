namespace ChessGame
{
    public enum Piece
    {
        None,
        WhitePawn, WhiteKnight, WhiteBishop, WhiteRook, WhiteQueen, WhiteKing,
        BlackPawn, BlackKnight, BlackBishop, BlackRook, BlackQueen, BlackKing
    }

    public enum PieceColor
    {
        White,
        Black
    }

    public enum Difficulty
    {
        Leguma = 0,           // Mutări complet aleatoare
        Bossule = 1,          // Capturi simple + mutări aleatoare
        Tata = 2,             // Minimax cu adâncime 2
        Zeu = 3               // Minimax cu adâncime 3 + evaluare pozițională
    }

    public struct Move
    {
        public int FromRow;
        public int FromCol;
        public int ToRow;
        public int ToCol;
        public bool IsCapture;

        public Move(int fromRow, int fromCol, int toRow, int toCol, bool isCapture = false)
        {
            FromRow = fromRow;
            FromCol = fromCol;
            ToRow = toRow;
            ToCol = toCol;
            IsCapture = isCapture;
        }
    }

    public class ChessBoard
    {
        private Piece[,] _board;
        public PieceColor CurrentTurn { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsCheckmate { get; private set; }
        public bool IsStalemate { get; private set; }
        public bool IsInCheck { get; private set; }

        public ChessBoard()
        {
            _board = new Piece[8, 8];
            InitializeBoard();
            CurrentTurn = PieceColor.White;
            IsGameOver = false;
            IsCheckmate = false;
            IsStalemate = false;
            IsInCheck = false;
        }

        private void InitializeBoard()
        {
            // Pioni negri
            for (int col = 0; col < 8; col++)
                _board[1, col] = Piece.BlackPawn;

            // Piese negre
            _board[0, 0] = Piece.BlackRook;
            _board[0, 1] = Piece.BlackKnight;
            _board[0, 2] = Piece.BlackBishop;
            _board[0, 3] = Piece.BlackQueen;
            _board[0, 4] = Piece.BlackKing;
            _board[0, 5] = Piece.BlackBishop;
            _board[0, 6] = Piece.BlackKnight;
            _board[0, 7] = Piece.BlackRook;

            // Pioni albi
            for (int col = 0; col < 8; col++)
                _board[6, col] = Piece.WhitePawn;

            // Piese albe
            _board[7, 0] = Piece.WhiteRook;
            _board[7, 1] = Piece.WhiteKnight;
            _board[7, 2] = Piece.WhiteBishop;
            _board[7, 3] = Piece.WhiteQueen;
            _board[7, 4] = Piece.WhiteKing;
            _board[7, 5] = Piece.WhiteBishop;
            _board[7, 6] = Piece.WhiteKnight;
            _board[7, 7] = Piece.WhiteRook;
        }

        public Piece GetPiece(int row, int col)
        {
            if (row < 0 || row > 7 || col < 0 || col > 7)
                return Piece.None;
            return _board[row, col];
        }

        public bool MakeMove(int fromRow, int fromCol, int toRow, int toCol)
        {
            var piece = _board[fromRow, fromCol];
            if (piece == Piece.None)
                return false;

            var expectedColor = CurrentTurn == PieceColor.White ? 
                (piece == Piece.WhitePawn || piece == Piece.WhiteKnight || piece == Piece.WhiteBishop || 
                 piece == Piece.WhiteRook || piece == Piece.WhiteQueen || piece == Piece.WhiteKing) :
                (piece == Piece.BlackPawn || piece == Piece.BlackKnight || piece == Piece.BlackBishop || 
                 piece == Piece.BlackRook || piece == Piece.BlackQueen || piece == Piece.BlackKing);

            if (!expectedColor)
                return false;

            if (!IsValidMove(fromRow, fromCol, toRow, toCol))
                return false;

            // Execută mutarea
            _board[toRow, toCol] = piece;
            _board[fromRow, fromCol] = Piece.None;

            // Promovare pion
            if (piece == Piece.WhitePawn && toRow == 0)
                _board[toRow, toCol] = Piece.WhiteQueen;
            else if (piece == Piece.BlackPawn && toRow == 7)
                _board[toRow, toCol] = Piece.BlackQueen;

            // Schimbă tura
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;

            // Verifică starea jocului
            CheckGameState();

            return true;
        }

        private bool IsValidMove(int fromRow, int fromCol, int toRow, int toCol)
        {
            var piece = _board[fromRow, fromCol];
            if (piece == Piece.None)
                return false;

            // Nu poți captura propria piesă
            var targetPiece = _board[toRow, toCol];
            if (targetPiece != Piece.None)
            {
                bool isSourceWhite = IsWhitePiece(piece);
                bool isTargetWhite = IsWhitePiece(targetPiece);
                if (isSourceWhite == isTargetWhite)
                    return false;
            }

            int dRow = toRow - fromRow;
            int dCol = toCol - fromCol;

            switch (piece)
            {
                case Piece.WhitePawn:
                case Piece.BlackPawn:
                    return IsValidPawnMove(fromRow, fromCol, toRow, toCol, piece);

                case Piece.WhiteKnight:
                case Piece.BlackKnight:
                    return (Math.Abs(dRow) == 2 && Math.Abs(dCol) == 1) || 
                           (Math.Abs(dRow) == 1 && Math.Abs(dCol) == 2);

                case Piece.WhiteBishop:
                case Piece.BlackBishop:
                    if (Math.Abs(dRow) != Math.Abs(dCol))
                        return false;
                    return IsPathClear(fromRow, fromCol, toRow, toCol);

                case Piece.WhiteRook:
                case Piece.BlackRook:
                    if (dRow != 0 && dCol != 0)
                        return false;
                    return IsPathClear(fromRow, fromCol, toRow, toCol);

                case Piece.WhiteQueen:
                case Piece.BlackQueen:
                    if (dRow != dCol && dRow != -dCol && dRow != 0 && dCol != 0)
                        return false;
                    return IsPathClear(fromRow, fromCol, toRow, toCol);

                case Piece.WhiteKing:
                case Piece.BlackKing:
                    return Math.Abs(dRow) <= 1 && Math.Abs(dCol) <= 1;

                default:
                    return false;
            }
        }

        private bool IsValidPawnMove(int fromRow, int fromCol, int toRow, int toCol, Piece piece)
        {
            bool isWhite = IsWhitePiece(piece);
            int direction = isWhite ? -1 : 1;
            int startRow = isWhite ? 6 : 1;

            int dRow = toRow - fromRow;
            int dCol = Math.Abs(toCol - fromCol);

            var targetPiece = _board[toRow, toCol];

            // Mutare simplă înainte
            if (dCol == 0 && targetPiece == Piece.None)
            {
                if (dRow == direction)
                    return true;
                if (fromRow == startRow && dRow == 2 * direction && _board[fromRow + direction, fromCol] == Piece.None)
                    return true;
            }

            // Captură diagonală
            if (dCol == 1 && dRow == direction && targetPiece != Piece.None)
                return true;

            return false;
        }

        private bool IsPathClear(int fromRow, int fromCol, int toRow, int toCol)
        {
            int dRow = Math.Sign(toRow - fromRow);
            int dCol = Math.Sign(toCol - fromCol);

            int r = fromRow + dRow;
            int c = fromCol + dCol;

            while (r != toRow || c != toCol)
            {
                if (_board[r, c] != Piece.None)
                    return false;
                r += dRow;
                c += dCol;
            }

            return true;
        }

        private bool IsWhitePiece(Piece piece)
        {
            return piece == Piece.WhiteKing || piece == Piece.WhiteQueen ||
                   piece == Piece.WhiteRook || piece == Piece.WhiteBishop ||
                   piece == Piece.WhiteKnight || piece == Piece.WhitePawn;
        }

        private void CheckGameState()
        {
            bool hasLegalMoves = false;
            
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var piece = _board[row, col];
                    if (piece == Piece.None)
                        continue;

                    bool isWhite = IsWhitePiece(piece);
                    if ((CurrentTurn == PieceColor.White && !isWhite) || 
                        (CurrentTurn == PieceColor.Black && isWhite))
                        continue;

                    for (int toRow = 0; toRow < 8; toRow++)
                    {
                        for (int toCol = 0; toCol < 8; toCol++)
                        {
                            if (IsValidMove(row, col, toRow, toCol))
                            {
                                // Simulează mutarea și verifică dacă regele e în șah
                                var capturedPiece = _board[toRow, toCol];
                                _board[toRow, toCol] = piece;
                                _board[row, col] = Piece.None;

                                if (!IsKingInCheck(CurrentTurn))
                                {
                                    hasLegalMoves = true;
                                }

                                _board[row, col] = piece;
                                _board[toRow, toCol] = capturedPiece;

                                if (hasLegalMoves)
                                    break;
                            }
                        }
                        if (hasLegalMoves)
                            break;
                    }
                    if (hasLegalMoves)
                        break;
                }
                if (hasLegalMoves)
                    break;
            }

            IsInCheck = IsKingInCheck(CurrentTurn);

            if (!hasLegalMoves)
            {
                IsGameOver = true;
                if (IsInCheck)
                    IsCheckmate = true;
                else
                    IsStalemate = true;
            }
        }

        private bool IsKingInCheck(PieceColor color)
        {
            int kingRow = -1, kingCol = -1;
            Piece kingPiece = color == PieceColor.White ? Piece.WhiteKing : Piece.BlackKing;

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    if (_board[row, col] == kingPiece)
                    {
                        kingRow = row;
                        kingCol = col;
                        break;
                    }
                }
                if (kingRow != -1)
                    break;
            }

            if (kingRow == -1)
                return true;

            // Verifică dacă vreo piesă adversă poate ataca regele
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var piece = _board[row, col];
                    if (piece == Piece.None)
                        continue;

                    bool isPieceWhite = IsWhitePiece(piece);
                    if ((color == PieceColor.White && isPieceWhite) || 
                        (color == PieceColor.Black && !isPieceWhite))
                        continue;

                    if (CanAttack(row, col, kingRow, kingCol, piece))
                        return true;
                }
            }

            return false;
        }

        private bool CanAttack(int fromRow, int fromCol, int toRow, int toCol, Piece piece)
        {
            int dRow = toRow - fromRow;
            int dCol = toCol - fromCol;

            switch (piece)
            {
                case Piece.WhitePawn:
                    return dRow == -1 && Math.Abs(dCol) == 1;
                case Piece.BlackPawn:
                    return dRow == 1 && Math.Abs(dCol) == 1;

                case Piece.WhiteKnight:
                case Piece.BlackKnight:
                    return (Math.Abs(dRow) == 2 && Math.Abs(dCol) == 1) || 
                           (Math.Abs(dRow) == 1 && Math.Abs(dCol) == 2);

                case Piece.WhiteBishop:
                case Piece.BlackBishop:
                    if (Math.Abs(dRow) != Math.Abs(dCol))
                        return false;
                    return IsPathClear(fromRow, fromCol, toRow, toCol);

                case Piece.WhiteRook:
                case Piece.BlackRook:
                    if (dRow != 0 && dCol != 0)
                        return false;
                    return IsPathClear(fromRow, fromCol, toRow, toCol);

                case Piece.WhiteQueen:
                case Piece.BlackQueen:
                    if (dRow != dCol && dRow != -dCol && dRow != 0 && dCol != 0)
                        return false;
                    return IsPathClear(fromRow, fromCol, toRow, toCol);

                case Piece.WhiteKing:
                case Piece.BlackKing:
                    return Math.Abs(dRow) <= 1 && Math.Abs(dCol) <= 1;

                default:
                    return false;
            }
        }

        public List<Move> GetAllLegalMoves(PieceColor color)
        {
            var moves = new List<Move>();

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var piece = _board[row, col];
                    if (piece == Piece.None)
                        continue;

                    bool isWhite = IsWhitePiece(piece);
                    if ((color == PieceColor.White && !isWhite) || 
                        (color == PieceColor.Black && isWhite))
                        continue;

                    for (int toRow = 0; toRow < 8; toRow++)
                    {
                        for (int toCol = 0; toCol < 8; toCol++)
                        {
                            if (IsValidMove(row, col, toRow, toCol))
                            {
                                // Verifică dacă mutarea lasă regele în șah
                                var capturedPiece = _board[toRow, toCol];
                                _board[toRow, toCol] = piece;
                                _board[row, col] = Piece.None;

                                if (!IsKingInCheck(color))
                                {
                                    moves.Add(new Move(row, col, toRow, toCol, capturedPiece != Piece.None));
                                }

                                _board[row, col] = piece;
                                _board[toRow, toCol] = capturedPiece;
                            }
                        }
                    }
                }
            }

            return moves;
        }

        public Move? GetBestMove(Difficulty difficulty)
        {
            var legalMoves = GetAllLegalMoves(CurrentTurn);

            if (legalMoves.Count == 0)
                return null;

            switch (difficulty)
            {
                case Difficulty.Leguma:
                    // Mutare complet aleatoare
                    var random = new Random();
                    return legalMoves[random.Next(legalMoves.Count)];

                case Difficulty.Bossule:
                    // Încearcă să captureze, altfel mutare aleatoare
                    var captures = legalMoves.Where(m => m.IsCapture).ToList();
                    if (captures.Count > 0)
                        return captures[new Random().Next(captures.Count)];
                    return legalMoves[new Random().Next(legalMoves.Count)];

                case Difficulty.Tata:
                    // Minimax cu adâncime 2
                    return MinimaxRoot(2, CurrentTurn);

                case Difficulty.Zeu:
                    // Minimax cu adâncime 3 + evaluare pozițională
                    return MinimaxRoot(3, CurrentTurn);

                default:
                    return legalMoves[new Random().Next(legalMoves.Count)];
            }
        }

        private Move? MinimaxRoot(int depth, PieceColor color)
        {
            var legalMoves = GetAllLegalMoves(color);
            if (legalMoves.Count == 0)
                return null;

            Move? bestMove = null;
            int bestValue = color == PieceColor.Black ? int.MinValue : int.MaxValue;
            var random = new Random();

            // Amestecă mutările pentru varietate când valorile sunt egale
            legalMoves = legalMoves.OrderBy(m => random.Next()).ToList();

            foreach (var move in legalMoves)
            {
                // Execută mutarea
                var capturedPiece = _board[move.ToRow, move.ToCol];
                _board[move.ToRow, move.ToCol] = _board[move.FromRow, move.FromCol];
                _board[move.FromRow, move.FromCol] = Piece.None;

                int value = Minimax(depth - 1, int.MinValue, int.MaxValue, color == PieceColor.White);

                // Anulează mutarea
                _board[move.FromRow, move.FromCol] = _board[move.ToRow, move.ToCol];
                _board[move.ToRow, move.ToCol] = capturedPiece;

                if (color == PieceColor.Black)
                {
                    if (value > bestValue)
                    {
                        bestValue = value;
                        bestMove = move;
                    }
                }
                else
                {
                    if (value < bestValue)
                    {
                        bestValue = value;
                        bestMove = move;
                    }
                }
            }

            return bestMove;
        }

        private int Minimax(int depth, int alpha, int beta, bool isMaximizing)
        {
            if (depth == 0)
                return EvaluateBoard();

            var color = isMaximizing ? PieceColor.Black : PieceColor.White;
            var legalMoves = GetAllLegalMoves(color);

            if (legalMoves.Count == 0)
            {
                if (IsKingInCheck(color))
                    return isMaximizing ? int.MinValue : int.MaxValue;
                return 0; // Pat
            }

            if (isMaximizing)
            {
                int maxEval = int.MinValue;
                foreach (var move in legalMoves)
                {
                    var capturedPiece = _board[move.ToRow, move.ToCol];
                    _board[move.ToRow, move.ToCol] = _board[move.FromRow, move.FromCol];
                    _board[move.FromRow, move.FromCol] = Piece.None;

                    int eval = Minimax(depth - 1, alpha, beta, false);

                    _board[move.FromRow, move.FromCol] = _board[move.ToRow, move.ToCol];
                    _board[move.ToRow, move.ToCol] = capturedPiece;

                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha)
                        break;
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var move in legalMoves)
                {
                    var capturedPiece = _board[move.ToRow, move.ToCol];
                    _board[move.ToRow, move.ToCol] = _board[move.FromRow, move.FromCol];
                    _board[move.FromRow, move.FromCol] = Piece.None;

                    int eval = Minimax(depth - 1, alpha, beta, true);

                    _board[move.FromRow, move.FromCol] = _board[move.ToRow, move.ToCol];
                    _board[move.ToRow, move.ToCol] = capturedPiece;

                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha)
                        break;
                }
                return minEval;
            }
        }

        private int EvaluateBoard()
        {
            int score = 0;

            var pieceValues = new Dictionary<Piece, int>
            {
                { Piece.WhitePawn, -100 }, { Piece.BlackPawn, 100 },
                { Piece.WhiteKnight, -320 }, { Piece.BlackKnight, 320 },
                { Piece.WhiteBishop, -330 }, { Piece.BlackBishop, 330 },
                { Piece.WhiteRook, -500 }, { Piece.BlackRook, 500 },
                { Piece.WhiteQueen, -900 }, { Piece.BlackQueen, 900 },
                { Piece.WhiteKing, -20000 }, { Piece.BlackKing, 20000 }
            };

            // Bonus pozițional pentru pioni (mai aproape de promovare)
            var pawnBonus = new int[] { 0, 5, 10, 20, 30, 50, 100, 0 };

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var piece = _board[row, col];
                    if (piece == Piece.None)
                        continue;

                    // Valoarea piesei
                    if (pieceValues.ContainsKey(piece))
                        score += pieceValues[piece];

                    // Bonus pozițional pentru pioni
                    if (piece == Piece.WhitePawn)
                        score -= pawnBonus[row];
                    else if (piece == Piece.BlackPawn)
                        score += pawnBonus[row];

                    // Bonus de centralitate pentru cai și nebuni
                    if (piece == Piece.WhiteKnight || piece == Piece.WhiteBishop)
                    {
                        int centerDist = Math.Abs(row - 3) + Math.Abs(col - 3);
                        score -= (4 - centerDist) * 5;
                    }
                    else if (piece == Piece.BlackKnight || piece == Piece.BlackBishop)
                    {
                        int centerDist = Math.Abs(row - 3) + Math.Abs(col - 3);
                        score += (4 - centerDist) * 5;
                    }
                }
            }

            return score;
        }
    }
}
