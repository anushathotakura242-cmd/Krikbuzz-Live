
import {
  Component,
  signal,
  computed,
  OnInit,
  OnDestroy,
  inject
} from '@angular/core';

import { Subscription } from 'rxjs';
import { CricketService } from './services/cricket';
import { AuthService } from './services/auth';
import { PredictionService } from './services/prediction';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit, OnDestroy {

  protected readonly title = signal('krikbuzz-client');

  private cricketService = inject(CricketService);
  private authService = inject(AuthService);
  private predictionService = inject(PredictionService);

  // Live cricket balls
  liveBalls = signal<any[]>([]);
  private ballSubscription?: Subscription;

  // Scoreboard
  totalRuns = signal(186);
  totalWickets = signal(4);
  ballsFaced = signal(110);

  // Calculate overs
  overs = computed(() => {
    const balls = this.ballsFaced();

    return `${Math.floor(balls / 6)}.${balls % 6}`;
  });

  // Calculate run rate
  runRate = computed(() => {
    const balls = this.ballsFaced();

    if (balls === 0) {
      return '0.00';
    }

    return (this.totalRuns() / (balls / 6)).toFixed(2);
  });

  // Initialize SignalR
  ngOnInit(): void {
    this.cricketService.startConnection()
    .then(() => {
  console.log('Waiting for next live ball...');
})

    this.ballSubscription = this.cricketService.ballUpdates$
      .subscribe(ballData => {

        // Avoid duplicate balls
        if (this.liveBalls().some(ball => ball.id === ballData.id)) {
          return;
        }

        // Add new ball to commentary
        this.liveBalls.update(balls => [
          ballData,
          ...balls
        ]);

        // Update total runs
        this.totalRuns.update(
          runs => runs + Number(ballData.runsScored || 0)
        );

        // Update wickets
        if (ballData.isWicket) {
          this.totalWickets.update(wickets => wickets + 1);
        }

        // Update balls faced
        const currentBallCount =
          Number(ballData.overNumber) * 6 +
          Number(ballData.ballNumber);

        this.ballsFaced.update(
          balls => Math.max(balls, currentBallCount)
        );

        console.log('New ball:', ballData);
      });

    // Start SignalR connection
    this.cricketService.startConnection()
      .catch(error => {
        console.error('SignalR connection failed:', error);
      });
  }

  // Stop subscription
  ngOnDestroy(): void {
    this.ballSubscription?.unsubscribe();
  }

  // -----------------------------
  // PREDICTION FUNCTIONALITY
  // -----------------------------

  selectedPrediction = signal<string>('');
  submittedPrediction = signal<string>('');
  predictionSuccess = signal(false);

  // Select prediction
  selectPrediction(option: string): void {

    this.selectedPrediction.set(option);

    this.submittedPrediction.set('');

    this.predictionSuccess.set(false);
  }

  // Submit prediction
  submitPrediction(): void {

    const userId = this.authService.getUserId();

    // Check login
    if (!userId) {

      this.predictionSuccess.set(false);

      this.submittedPrediction.set(
        'Please login before submitting a prediction.'
      );

      return;
    }

    // Check prediction selection
    if (!this.selectedPrediction()) {

      this.predictionSuccess.set(false);

      this.submittedPrediction.set(
        'Please select a prediction first.'
      );

      return;
    }

    // Prepare prediction data
    const predictionData = {
      matchId: 1,
      userId: userId,
      predictedOutcome: this.selectedPrediction()
    };

    // Send prediction to backend
    this.predictionService.submitPrediction(predictionData)
      .subscribe({

        // When prediction is successful
        next: (response) => {

          this.submittedPrediction.set(
            this.selectedPrediction()
          );

          this.predictionSuccess.set(true);

          console.log('Prediction saved:', response);
        },

        // When prediction fails
        error: (error) => {

          console.error('Prediction error:', error);

          this.predictionSuccess.set(false);

          const message =
            error.error?.message ||
            error.error?.title ||
            'Unable to submit prediction. Please try again.';

          this.submittedPrediction.set(message);
        }
      });
  }

  // -----------------------------
  // LOGIN AND REGISTRATION MODALS
  // -----------------------------

  showLogin = signal(false);
  showRegister = signal(false);

  openLogin(): void {

    this.showRegister.set(false);
    this.showLogin.set(true);
  }

  openRegister(): void {

    this.showLogin.set(false);
    this.showRegister.set(true);
  }

  closeLogin(): void {

    this.showLogin.set(false);
  }

  closeRegister(): void {

    this.showRegister.set(false);
  }

  // -----------------------------
  // AUTHENTICATION FORM FIELDS
  // -----------------------------

  displayName = signal('');
  registerEmail = signal('');
  registerPassword = signal('');

  loginEmail = signal('');
  loginPassword = signal('');

  authMessage = signal('');
  authError = signal(false);

  loggedInUser = signal('');

  // -----------------------------
  // REGISTER USER
  // -----------------------------

  registerUser(): void {

    const data = {
      displayName: this.displayName(),
      email: this.registerEmail(),
      password: this.registerPassword()
    };

    this.authService.register(data).subscribe({

      next: (response) => {

        this.authMessage.set(
          response.message || 'Registration successful! Please login.'
        );

        this.authError.set(false);

        this.displayName.set('');
        this.registerEmail.set('');
        this.registerPassword.set('');
      },

      error: (error) => {

        console.error('Registration error:', error);

        const details =
          error.error?.message ||
          error.error?.title ||
          error.message;

        this.authMessage.set(
          `Registration failed: ${details}`
        );

        this.authError.set(true);
      }
    });
  }

  // -----------------------------
  // LOGIN USER
  // -----------------------------

  loginUser(): void {

    const data = {
      email: this.loginEmail(),
      password: this.loginPassword()
    };

    this.authService.login(data).subscribe({

      next: (response) => {

        this.loggedInUser.set(
          response.displayName || response.email
        );

        this.authMessage.set('Login successful!');

        this.authError.set(false);

        this.loginEmail.set('');
        this.loginPassword.set('');

        this.closeLogin();
      },

      error: (error) => {

        console.error('Login error:', error);

        this.authMessage.set(
          error.error?.message || 'Login failed. Please try again.'
        );

        this.authError.set(true);
      }
    });
  }

  // -----------------------------
  // LOGOUT USER
  // -----------------------------

  logoutUser(): void {

    this.authService.logout();

    this.loggedInUser.set('');

    this.authMessage.set(
      'You have logged out successfully.'
    );

    this.authError.set(false);
  }

}
