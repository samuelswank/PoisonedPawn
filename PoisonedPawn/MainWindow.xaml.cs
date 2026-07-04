using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PoisonedPawn
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public struct ChessBoardParts
        {
            public Grid MainGrid { get; set; }
            public Grid TopLabelsGrid { get; set; }
            public Grid BottomLabelsGrid { get; set; }
            public Grid LeftLabelsGrid { get; set; }
            public Grid RightLabelsGrid { get; set; }
            public Grid ChessBoardGrid { get; set; }
        }

        public ChessBoardParts Board { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Board = new ChessBoardParts
            {
                MainGrid = this.MainGrid,
                TopLabelsGrid = this.TopLabels,
                BottomLabelsGrid = this.BottomLabels,
                LeftLabelsGrid = this.LeftLabels,
                RightLabelsGrid = this.RightLabels,
                ChessBoardGrid = this.ChessBoard
            };

            BoardUIGenerator.GenerateBoard(Board, BoardAndPieceColor.White);
        }
    }
}