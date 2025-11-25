using board;

namespace chess
{
    class King : Piece
    {
        public King(Board tab, Color color) : base(tab, color)
        {

        }

        public override string ToString()
        {
            return "K";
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

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }

            // North East
            pos.setValues(position.line - 1, position.column + 1);

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }

            // right
            pos.setValues(position.line, position.column + 1);

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }

            // se below
            pos.setValues(position.line + 1, position.column + 1);

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }

            // bellow
            pos.setValues(position.line + 1, position.column);

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }

            // south west
            pos.setValues(position.line + 1, position.column - 1);

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }

            // left
            pos.setValues(position.line, position.column - 1);

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }


            // northwest
            pos.setValues(position.line - 1, position.column - 1);

            if (tab.validPosition(pos) && canMoveTo(pos))
            {
                mat[pos.line, pos.column] = true;
            }

            return mat;
        }
    }
}
