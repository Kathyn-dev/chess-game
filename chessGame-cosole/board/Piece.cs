namespace board
{
    abstract class Piece
    {
        public Position position { get; set; }
        public Color color { get; protected set; }
        public int moveCount { get; protected set; }
        public Board tab { get; protected set; }

        public Piece(Board tab, Color color)
        {
            this.position = null;
            this.tab = tab;
            this.color = color;
            this.moveCount = 0;
        }

        public void incrementMoveCount()
        {
            moveCount++;
        }

        public abstract bool[,] possibleMoviments();



    }
}
