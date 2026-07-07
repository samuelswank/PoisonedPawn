using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn.Pieces
{
    internal class Knight : ChessPiece
    {
        public override byte Value => 3;

        public Knight(BoardAndPieceColor chessPieceColor, Tuple<byte, byte> startPosition)
            : base(chessPieceColor, startPosition)
        {

        }

        public override string ToString()
        {
            return "Knight";
        }

        public override string GetUnicode()
        {
            int codePoint = (pieceColor == BoardAndPieceColor.White) ? 0x2658 : 0x265E;
            return char.ConvertFromUtf32(codePoint);
        }

        public override bool MoveIsLegal(Tuple<byte, byte> newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
