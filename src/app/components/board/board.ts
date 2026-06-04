import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-board',
  imports: [CommonModule, FormsModule],
  templateUrl: './board.html',
  styleUrl: './board.css'
})
export class BoardComponent {
  // Setup screen
  setupDone: boolean = false;
  player1Name: string = '';
  player1Symbol: 'X' | 'O' = 'X';
  player2Name: string = '';

  get player2Symbol(): 'X' | 'O' {
    return this.player1Symbol === 'X' ? 'O' : 'X';
  }

  // Game state
  cells: string[] = ['', '', '', '', '', '', '', '', ''];
  currentPlayer: 'X' | 'O' = 'X';
  gameOver: boolean = false;
  message: string = '';
  showMessage: boolean = false;
  scores: { X: number; O: number; draws: number } = { X: 0, O: 0, draws: 0 };
  winningCells: number[] = [];

  winPatterns = [
    [0, 1, 2], [3, 4, 5], [6, 7, 8],
    [0, 3, 6], [1, 4, 7], [2, 5, 8],
    [0, 4, 8], [2, 4, 6]
  ];

  get currentPlayerName(): string {
    return this.currentPlayer === this.player1Symbol
      ? this.player1Name
      : this.player2Name;
  }

  getName(symbol: 'X' | 'O'): string {
    return symbol === this.player1Symbol ? this.player1Name : this.player2Name;
  }

  startGame() {
    if (!this.player1Name.trim() || !this.player2Name.trim()) return;
    this.player1Name = this.player1Name.trim();
    this.player2Name = this.player2Name.trim();
    this.currentPlayer = this.player1Symbol;
    this.setupDone = true;
  }

  clickCell(index: number) {
    if (this.cells[index] !== '' || this.gameOver) return;

    this.cells[index] = this.currentPlayer;
    const winner = this.checkWinner();

    if (winner) {
      this.winningCells = winner;
      this.message = `${this.currentPlayerName} Wins! 🎉`;
      this.showMessage = true;
      this.scores[this.currentPlayer]++;
      this.gameOver = true;
      return;
    }

    if (!this.cells.includes('')) {
      this.message = "It's a Draw! 🤝";
      this.showMessage = true;
      this.scores.draws++;
      this.gameOver = true;
      return;
    }

    this.currentPlayer = this.currentPlayer === 'X' ? 'O' : 'X';
  }

  checkWinner(): number[] | null {
    for (let pattern of this.winPatterns) {
      const [a, b, c] = pattern;
      if (
        this.cells[a] !== '' &&
        this.cells[a] === this.cells[b] &&
        this.cells[b] === this.cells[c]
      ) {
        return pattern;
      }
    }
    return null;
  }

  resetGame() {
    this.cells = ['', '', '', '', '', '', '', '', ''];
    this.currentPlayer = this.player1Symbol;
    this.gameOver = false;
    this.showMessage = false;
    this.message = '';
    this.winningCells = [];
  }

  playAgain() {
    this.resetGame();
  }

  backToSetup() {
    this.setupDone = false;
    this.scores = { X: 0, O: 0, draws: 0 };
    this.resetGame();
  }

  isWinningCell(index: number): boolean {
    return this.winningCells.includes(index);
  }
}
