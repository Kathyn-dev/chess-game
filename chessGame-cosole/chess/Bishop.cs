using board;

namespace chess
{
    class Bishop : Piece
    {
        public Bishop(Board tab, Color color) : base(tab, color)
        {

        }

        public override string ToString()
        {
            return "B";
        }

        private bool canMoveTo(Position pos)
        {
            Piece p = tab.piece(pos);
            return p == null || p.color != color;
        }

        public override bool[,] possibleMoviments()
        {
            bool[,] mat = new bool[tab.lines, tab.columns];
            Position pos = new Position(0, 0);

            // above
            pos.setValues(position.line - 1, position.column);

            while (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
                if (tab.piece(pos) != null && tab.piece(pos).color != color)
                {
                    break;
                }
                pos.line = pos.line - 1;
            }

            // bellow
            pos.setValues(position.line + 1, position.column);

            while (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
                if (tab.piece(pos) != null && tab.piece(pos).color != color)
                {
                    break;
                }
                pos.line = pos.line + 1;
            }

            // rigth
            pos.setValues(position.line, position.column + 1);

            while (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
                if (tab.piece(pos) != null && tab.piece(pos).color != color)
                {
                    break;
                }
                pos.column = pos.column + 1;
            }

            // left
            pos.setValues(position.line, position.column - 1);

            while (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
                if (tab.piece(pos) != null && tab.piece(pos).color != color)
                {
                    break;
                }
                pos.column = pos.column - 1;
            }

            return mat;
        }
    }
}