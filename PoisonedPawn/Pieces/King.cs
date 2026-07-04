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

        public override bool MoveIsLegal(Tuple<byte, byte> newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
