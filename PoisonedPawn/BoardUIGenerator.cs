using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows;
using System.Windows.Shapes;

namespace PoisonedPawn
{
    public class BoardUIGenerator
    {

        public static string[] alphabet = { "A", "B", "C", "D", "E", "F", "G", "H" };

        // Light 215, 192, 180
        //  Dark 151, 105,  86
        public static readonly SolidColorBrush whiteSquareColor = new SolidColorBrush(Color.FromRgb(215, 192, 180));
        public static readonly SolidColorBrush blackSquareColor = new SolidColorBrush(Color.FromRgb(151, 105, 86));

        public static void GenerateBoard(MainWindow.ChessBoardParts board, BoardAndPieceColor displayMode)
        {
            SetBoardBackground(board);
            GenerateBoardLabels(board, displayMode);
            GenerateChessBoard(board);

            BoardDataManager boardDataManager = new BoardDataManager();
        }

        private static void SetBoardBackground(MainWindow.ChessBoardParts board)
        {
            board.MainGrid.Background = blackSquareColor;
        }

        private static void GenerateBoardLabels(MainWindow.ChessBoardParts board, BoardAndPieceColor displayMode)
        {
            GenerateColumnLabels(board);
            GenerateRowLabels(board, displayMode);
        }

        private static void GenerateColumnLabels(MainWindow.ChessBoardParts board)
        {
            for (byte i = 0; i < 8; ++i) 
            {
                // Top Labels
                Label? topLabel = board.TopLabelsGrid.FindName($"ColumnLabelTop{i}") as Label;
                if (topLabel != null)
                {
                    topLabel.LayoutTransform = new RotateTransform(180);
                    topLabel.HorizontalContentAlignment = HorizontalAlignment.Center;
                    topLabel.Content = alphabet[i];
                    topLabel.Foreground = whiteSquareColor;
                }

                // Bottom Labels
                Label? bottomLabel = board.BottomLabelsGrid.FindName($"ColumnLabelBottom{i}") as Label;
                if (bottomLabel != null)
                {
                    bottomLabel.HorizontalContentAlignment = HorizontalAlignment.Center;
                    bottomLabel.Content = alphabet[i];
                    bottomLabel.Foreground = whiteSquareColor;
                }
            }
        }

        private static void GenerateRowLabels(MainWindow.ChessBoardParts board, BoardAndPieceColor displayMode)
        {
            for (byte i = 0; i < 8; ++i)
            {
                Label? leftLabel = board.LeftLabelsGrid.FindName($"RowLabelLeft{i}") as Label;
                if (leftLabel != null)
                {
                    leftLabel.HorizontalContentAlignment = HorizontalAlignment.Center;
                    leftLabel.VerticalContentAlignment = VerticalAlignment.Center;

                    if (displayMode == BoardAndPieceColor.White)
                        leftLabel.Content = 8 - (i % 8);
                    else
                        leftLabel.Content = i + 1;

                    leftLabel.Foreground = whiteSquareColor;
                }

                Label? rightLabel = board.RightLabelsGrid.FindName($"RowLabelRight{i}") as Label;
                if (rightLabel != null)
                {
                    rightLabel.HorizontalAlignment = HorizontalAlignment.Center;
                    rightLabel.VerticalContentAlignment = VerticalAlignment.Center;
                    rightLabel.LayoutTransform = new RotateTransform(180);

                    if (displayMode == BoardAndPieceColor.White)
                        rightLabel.Content = 8 - (i % 8);
                    else
                        rightLabel.Content = i + 1;

                    rightLabel.Foreground = whiteSquareColor;
                }
            }
        }

        private static void GenerateChessBoard(MainWindow.ChessBoardParts board)
        {
            List<Rectangle> chessSquares = board.ChessBoardGrid.Children.OfType<Rectangle>().ToList();
            BoardAndPieceColor startRowDisplayMode = BoardAndPieceColor.Black;
            for (byte i = 0; i < chessSquares.Count; ++i)
            {
                Rectangle currentRectangle = chessSquares[i];

                if ((i % 8) == 0)
                    ToggleStartColor(ref startRowDisplayMode);

                if (startRowDisplayMode == BoardAndPieceColor.White)
                    currentRectangle.Fill = (i % 2 == 0) ? whiteSquareColor : blackSquareColor;
                else
                    currentRectangle.Fill = (i % 2 == 0) ? blackSquareColor : whiteSquareColor;
            }
        }

        private static void ToggleStartColor(ref BoardAndPieceColor displayMode)
        {
            if (displayMode == BoardAndPieceColor.White) 
                displayMode = BoardAndPieceColor.Black;
            else
                displayMode = BoardAndPieceColor.White;
        }

        private static void GeneratePieces(BoardDataManager boardDataManager, MainWindow.ChessBoardParts board)
        {
            for (byte i = 0; i < 8; ++i)
            {
                for (byte j = 0; j < 8; ++j)
                {
                    Label pieceLabel = new Label();
                    pieceLabel.Content = boardDataManager.boardData[i, j].ToString();

                    Rectangle square = GetGridElement(board.ChessBoardGrid, i, j) as Rectangle;
                    //if (square != null)
                        
                }
            }
        }

        private static UIElement GetGridElement(Grid grid, int row, int col)
        {
            foreach (UIElement child in grid.Children)
            {
                int childRow = Grid.GetRow(child);
                int childCol = Grid.GetColumn(child);

                if (childRow == row && childCol == col)
                    return child;
            }

            return null;
        }
    }
}
