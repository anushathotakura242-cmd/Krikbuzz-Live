
import { Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  LogLevel
} from '@microsoft/signalr';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CricketService {

  private hubConnection?: HubConnection;

  private ballUpdateSource = new Subject<any>();

  ballUpdates$ = this.ballUpdateSource.asObservable();

  startConnection(): Promise<void> {

    this.hubConnection = new HubConnectionBuilder()
      .withUrl('https://localhost:7241/cricketHub')
      .configureLogging(LogLevel.Information)
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ReceiveBallUpdate', (ballData) => {
      console.log('Live Ball Update:', ballData);

      this.ballUpdateSource.next(ballData);
    });

    return this.hubConnection.start()
      .then(() => {
        console.log('SignalR Connected Successfully!');
      })
      .catch(error => {
        console.error('SignalR Connection Error:', error);
        throw error;
      });
  }
}
