using board;

namespace chess
{
    class Horse : Piece
    {
        public Horse(Board tab, Color color) : base(tab, color)
        {

        }

        public override string ToString()
        {
            return "H";
        }
    }
}