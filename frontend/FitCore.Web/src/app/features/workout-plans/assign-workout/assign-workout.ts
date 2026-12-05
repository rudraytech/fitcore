import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { routes } from '../../../app.routes';
import { RouterModule } from '@angular/router';
import { WorkoutPlan, WorkoutPlanDto } from '../../../core/services/workout-plan';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

interface MemberOption {
  id: string;
  firstName: string;
  lastName: string;
}

@Component({
  selector: 'app-assign-workout',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './assign-workout.html',
  styleUrl: './assign-workout.scss',
})
export class AssignWorkout implements OnInit {
  private readonly service = inject(WorkoutPlan);
  private readonly http = inject(HttpClient);

  plans: WorkoutPlanDto[] = [];
  members: MemberOption[] = [];

  model = {
    memberId: '',
    workoutPlanId: '',
    startDate: new Date().toISOString().slice(0, 10),
    trainerId: '',
    notes: ''
  };

  loading = false;
  saving = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadOptions();
  }

  private get apiBase(): string {
    const base = environment.apiUrl.replace(/\/$/, '');
    return base.endsWith('/api') ? base : `${base}/api`;
  }

  loadOptions(): void {
    this.loading = true;

    this.service.getPlans(false).subscribe({
      next: result => this.plans = result,
      error: () => this.errorMessage = 'Unable to load workout plans.'
    });

    // This assumes your existing Members API returns firstName and lastName.
    this.http.get<MemberOption[]>(`${this.apiBase}/members`)
      .subscribe({
        next: result => {
          this.members = result;
          this.loading = false;
        },
        error: () => {
          this.errorMessage = 'Unable to load members.';
          this.loading = false;
        }
      });
  }

  assign(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.model.memberId || !this.model.workoutPlanId ||
        !this.model.startDate || !this.model.trainerId) {
      this.errorMessage =
        'Select a member, workout plan, start date and trainer.';
      return;
    }

    this.saving = true;

    this.service.assignPlan({
      memberId: this.model.memberId,
      workoutPlanId: this.model.workoutPlanId,
      startDate: this.model.startDate,
      trainerId: this.model.trainerId,
      notes: this.model.notes
    }).subscribe({
      next: () => {
        this.saving = false;
        this.successMessage = 'Workout plan assigned successfully.';
        this.model.notes = '';
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to assign workout plan.';
      }
    });
  }
}
