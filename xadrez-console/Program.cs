using board;
using chess;

namespace xadrez_console
{
    class Program
    {
        static void Main(string[] args)
        {
            Board tab = new Board(8, 8);

            tab.placePiece(new King(tab, Color.Black), new Position(0, 0));
            tab.placePiece(new Queen(tab, Color.Orange), new Position(1, 3));
            tab.placePiece(new Tower(tab,Color.Yellow), new Position(2, 4));

            Screen.pintBoard(tab);

            Console.ReadLine();

        }
    }
}
