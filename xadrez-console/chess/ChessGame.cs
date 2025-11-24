using System;
using board;

namespace chess
{
    class ChessGame
    {
        public Board tab { get; private set; }
        private int turn;
        private Color currentPlayer;
        public bool finished { get; private set; }
        public ChessGame()
        {
            tab = new Board(8, 8);
            turn = 1;
            currentPlayer = Color.White;
            finished = false;
            placePieces();
        }

        public void movePiece(Position origin, Position destination)
        {
            Piece p = tab.removePiece(origin);
            p.incrementMoveCount();
            Piece capturedPiece = tab.removePiece(destination);
            tab.placePiece(p, destination);
        }

        public void placePieces() {
            tab.placePiece(new King(tab, Color.White), new PositionChess('a', 1).toPosition());
            tab.placePiece(new Tower(tab, Color.White), new PositionChess('h', 1).toPosition());
            tab.placePiece(new Pawn(tab, Color.Black), new PositionChess('a', 8).toPosition());
            tab.placePiece(new Queen(tab, Color.Black), new PositionChess('h', 8).toPosition());
        }
    }
}
