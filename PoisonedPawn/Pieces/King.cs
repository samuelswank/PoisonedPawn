using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn.Pieces
{
    internal class King : ChessPiece
    {
        public override byte Value => 38;

        public King(BoardAndPieceColor chessPieceColor, Tuple<byte, byte> startPosition)
            : base(chessPieceColor, startPosition)
        {

        }

        public override string ToString()
        {
            return "King";
        }

        public override string GetUnicode()
        {
            int codePoint = (pieceColor == BoardAndPieceColor.White) ? 0x2654 : 0x265A;
            return char.ConvertFromUtf32(codePoint);
        }

        public override bool MoveIsLegal(Tuple<byte, byte> newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
