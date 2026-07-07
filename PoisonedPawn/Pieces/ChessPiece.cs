using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn.Pieces
{
    internal abstract class ChessPiece
    {
        public virtual byte Value { get; } = 0;
        public BoardAndPieceColor pieceColor { get; set; }
        public Tuple<byte, byte> startPosition { get; set; }
        public Tuple<byte, byte> currentPosition { get; set; }

        public ChessPiece(BoardAndPieceColor chessPieceColor, Tuple<byte, byte> startPos) 
        {
            pieceColor = chessPieceColor;
            startPosition = startPos;
        }

        public override string ToString()
        {
            return "Chess Piece";
        }

        public virtual string GetUnicode()
        {
            return "Chess Piece";
        }

        public virtual void Move(Tuple<byte, byte> newPosition)
        {
            if (MoveIsLegal(newPosition))
                currentPosition = newPosition;
        }

        public abstract bool MoveIsLegal(Tuple<byte, byte> newPosition);
    }
}
