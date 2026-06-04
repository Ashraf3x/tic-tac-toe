import { Component } from '@angular/core';
import { BoardComponent } from './components/board/board';

@Component({
  selector: 'app-root',
  imports: [BoardComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  title = 'tic-tac-toe';
}
