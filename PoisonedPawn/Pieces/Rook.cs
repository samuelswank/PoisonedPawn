using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn.Pieces
{
    internal class Rook : ChessPiece
    {
        public override byte Value => 5;

        public Rook(BoardAndPieceColor chessPieceColor, Tuple<byte, byte> startPosition)
            : base(chessPieceColor, startPosition)
        {

        }

        public override string ToString()
        {
            return "Rook";
        }

        public override string GetUnicode()
        {
            int codePoint = (pieceColor == BoardAndPieceColor.White) ? 0x2656 : 0x265C;
            return char.ConvertFromUtf32(codePoint);
        }

        public override bool MoveIsLegal(Tuple<byte, byte> newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
