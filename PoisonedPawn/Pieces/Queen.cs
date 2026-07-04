using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn.Pieces
{
    internal class Queen : ChessPiece
    {
        public override byte Value => 9;

        public Queen(BoardAndPieceColor chessPieceColor, Tuple<byte, byte> startPosition)
            : base(chessPieceColor, startPosition)
        {

        }

        public override string ToString()
        {
            return "Queen";
        }

        public override bool MoveIsLegal(Tuple<byte, byte> newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
