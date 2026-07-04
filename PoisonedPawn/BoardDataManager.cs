using PoisonedPawn.Pieces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn
{
    public enum BoardAndPieceColor
    {
        Black,
        White
    }
    internal class BoardDataManager
    {
        public ChessPiece[,] boardData = new ChessPiece[8, 8];

        public BoardDataManager() 
        {
            PopulateBoard();
        }

        private void PopulateBoard()
        {
            // Populating Black Pieces
            PopulateTopRow();
            Populate2ndRow();

            // Populating White Pieces
            Populate7thRow();
            PopulateBottomRow();
        }

        private void PopulateTopRow()
        {
            Rook rookA8 = new Rook(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 0));
            Knight knightB8 = new Knight(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 1));
            Bishop bishopC8 = new Bishop(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 2));
            Queen queenD8 = new Queen(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 3));
            King kingE8 = new King(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 4));
            Bishop bishopF8 = new Bishop(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 5));
            Knight knightG8 = new Knight(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 6));
            Rook rookH8 = new Rook(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 7));

            boardData[0, 0] = rookA8;
            boardData[0, 1] = knightB8;
            boardData[0, 2] = bishopC8;
            boardData[0, 3] = queenD8;
            boardData[0, 5] = kingE8;
            boardData[0, 6]= bishopF8;
            boardData[0, 6] = knightG8;
            boardData[0, 7]= rookH8;
        }

        private void Populate2ndRow()
        {
            for (byte i = 0; i < 8; ++i)
            {
                Pawn pawn = new Pawn(BoardAndPieceColor.Black, new Tuple<byte, byte>(1, i));
                boardData[1, i] = pawn;
            }
        }

        private void Populate7thRow()
        {
            for (byte i = 0; i < 8; ++i)
            {
                Pawn pawn = new Pawn(BoardAndPieceColor.Black, new Tuple<byte, byte>(6, i));
                boardData[6, i] = pawn;
            }
        }

        private void PopulateBottomRow()
        {
            Rook rookA1 = new Rook(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 0));
            Knight knightB1 = new Knight(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 1));
            Bishop bishopC1 = new Bishop(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 2));
            Queen queenD1 = new Queen(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 3));
            King kingE1 = new King(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 4));
            Bishop bishopF1 = new Bishop(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 5));
            Knight knightG1 = new Knight(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 6));
            Rook rookH1 = new Rook(BoardAndPieceColor.Black, new Tuple<byte, byte>(0, 7));

            boardData[7, 0] = rookA1;
            boardData[7, 1] = knightB1;
            boardData[7, 2] = bishopC1;
            boardData[7, 3] = queenD1;
            boardData[7, 4] = kingE1;
            boardData[7, 5] = bishopF1;
            boardData[7, 6] = knightG1;
            boardData[7, 7] = rookH1;
        }
    }
}
