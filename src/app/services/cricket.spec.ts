
import { Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  LogLevel
} from '@microsoft/signalr';

@Injectable({
  providedIn: 'root'
})
export class CricketService {

  private hubConnection?: HubConnection;

  // Connect Angular to ASP.NET Core SignalR Hub
  startConnection(): Promise<void> {

    this.hubConnection = new HubConnectionBuilder()
      .withUrl('https://localhost:7241/cricketHub')
      .configureLogging(LogLevel.Information)
      .withAutomaticReconnect()
      .build();

    // Listen for new ball updates
    this.hubConnection.on('ReceiveBallUpdate', (ballData) => {
      console.log('Live Ball Update:', ballData);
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
