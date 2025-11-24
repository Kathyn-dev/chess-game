using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace board
{
    class Piece
    {
        public Position position { get; set; }
        public Color color { get; protected set; }
        public int moveCount { get; protected set; }
        public Board tab { get; protected set; }

        public Piece(Position position, Board tab, Color color)
        {
            this.position = position;
            this.tab = tab;
            this.color = color;
            this.moveCount = 0;
        }
    }
}
