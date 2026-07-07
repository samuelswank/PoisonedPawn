using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PoisonedPawn.Pieces
{
    internal class Pawn : ChessPiece
    {
        public override byte Value => 1;

        public Pawn(BoardAndPieceColor chessPieceColor, Tuple<byte, byte> startPosition)
            : base(chessPieceColor, startPosition)
        {
        
        }

        public override string ToString()
        {
            return "Pawn";
        }

        public override string GetUnicode()
        {
            int codePoint = (pieceColor == BoardAndPieceColor.White) ? 0x2659 : 0x265F;
            return char.ConvertFromUtf32(codePoint);
        }

        public override bool MoveIsLegal(Tuple<byte, byte> newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
