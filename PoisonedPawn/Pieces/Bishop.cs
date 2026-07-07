using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn.Pieces
{
    internal class Bishop : ChessPiece
    {
        public override byte Value => 3;

        public Bishop(BoardAndPieceColor chessPieceColor, Tuple<byte, byte> startPosition)
            : base(chessPieceColor, startPosition) 
        {

        }

        public override string ToString()
        {
            return "Bishop";
        }

        public override string GetUnicode()
        {
            int codePoint = (pieceColor == BoardAndPieceColor.White) ? 0x2657 : 0x265D;
            return char.ConvertFromUtf32(codePoint);
        }

        public override bool MoveIsLegal(Tuple<byte, byte> newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
