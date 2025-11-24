using board;
using chess;

namespace xadrez_console
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ChessGame game = new ChessGame();

                while(!game.finished)
                {
                    Console.Clear();
                    Screen.pintBoard(game.tab);

                    Console.WriteLine();
                    Console.Write("Origin: ");
                    Position origin = Screen.readPositionChess().toPosition();

                    Console.Write("Destination: ");
                    Position destination = Screen.readPositionChess().toPosition();

                    game.movePiece(origin, destination);

                }

                
            }
            catch (BoardException e)
            {
                Console.WriteLine(e.Message);
            }


            Console.ReadLine();

        }
    }
}
