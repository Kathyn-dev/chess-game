using board;
using chess;

namespace xadrez_console
{
    class Program
    {
        static void Main(string[] args)
        {
            //try { 
            //Board tab = new Board(8, 8);

            //tab.placePiece(new King(tab, Color.Black), new Position(0, 0));
            //tab.placePiece(new Queen(tab, Color.Orange), new Position(1, 3));
            //tab.placePiece(new King(tab, Color.Orange), new Position(1, 5));
            //tab.placePiece(new Tower(tab,Color.Yellow), new Position(2, 4));

            //Screen.pintBoard(tab);
            //}
            //catch (BoardException e)
            //{
            //    Console.WriteLine(e.Message);
            //}

            PositionChess pos = new PositionChess('c', 7);
            Console.WriteLine(pos);
            Console.WriteLine(pos.toPosition());

            Console.ReadLine();

        }
    }
}
