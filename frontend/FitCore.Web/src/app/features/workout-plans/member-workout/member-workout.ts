import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MemberWorkoutPlanDto, MemberWorkoutSessionDto, WorkoutPlan } from '../../../core/services/workout-plan';

@Component({
  selector: 'app-member-workout',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './member-workout.html',
  styleUrl: './member-workout.scss',
})
export class MemberWorkout implements OnInit {
  private readonly service = inject(WorkoutPlan);

  assignments: MemberWorkoutPlanDto[] = [];
  sessions: MemberWorkoutSessionDto[] = [];

  selectedAssignmentId = '';
  selectedSession: MemberWorkoutSessionDto | null = null;

  notes = '';
  durationMinutes: number | null = null;

  loading = false;
  saving = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadAssignments();
  }

  loadAssignments(): void {
    this.loading = true;

    this.service.getAssignments().subscribe({
      next: result => {
        this.assignments = result;
        this.loading = false;

        if (result.length) {
          this.selectAssignment(result[0].id);
        }
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to load workout assignments.';
        this.loading = false;
      }
    });
  }

  selectAssignment(id: string): void {
    this.selectedAssignmentId = id;
    this.selectedSession = null;
    this.notes = '';
    this.durationMinutes = null;

    this.service.getSessions(id).subscribe({
      next: result => this.sessions = result,
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to load workout sessions.';
      }
    });
  }

  selectSession(session: MemberWorkoutSessionDto): void {
    this.selectedSession = session;
    this.notes = session.notes ?? '';
    this.durationMinutes = session.durationMinutes ?? null;
    this.errorMessage = '';
    this.successMessage = '';
  }

  start(): void {
    if (!this.selectedSession) return;

    this.service.startSession(this.selectedSession.id).subscribe({
      next: () => {
        if (this.selectedSession) {
          this.selectedSession.status = 'InProgress';
        }
        this.successMessage = 'Workout started.';
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to start workout.';
      }
    });
  }

  saveProgress(): void {
    if (!this.selectedSession) return;

    const session = this.selectedSession;

    this.saving = true;
    this.errorMessage = '';

    this.service.saveSession(session.id, {
      notes: this.notes,
      durationMinutes: this.durationMinutes ?? undefined,
      exercises: session.exercises.map(exercise => ({
        exerciseId: exercise.exerciseId,
        status: exercise.status,
        notes: exercise.notes ?? '',
        sets: exercise.sets.map(set => ({
          setNumber: set.setNumber,
          targetReps: set.targetReps,
          actualReps: Number(set.actualReps),
          weightKg: set.weightKg,
          durationSeconds: set.durationSeconds,
          isCompleted: set.isCompleted
        }))
      }))
    }).subscribe({
      next: () => {
        this.saving = false;
        this.successMessage = 'Workout progress saved.';
      },
      error: error => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to save workout progress.';
      }
    });
  }

  finish(skipped = false): void {
    if (!this.selectedSession) return;

    this.service.finishSession(
      this.selectedSession.id, skipped, this.notes
    ).subscribe({
      next: () => {
        this.successMessage = skipped
          ? 'Workout marked as skipped.'
          : 'Workout completed.';

        if (this.selectedSession) {
          this.selectedSession.status = skipped ? 'Skipped' : 'Completed';
        }
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to finish workout.';
      }
    });
  }

  get completedSessions(): number {
    return this.sessions.filter(x => x.status === 'Completed').length;
  }

  get completionPercentage(): number {
    if (!this.sessions.length) return 0;
    return Math.round(
      this.completedSessions / this.sessions.length * 100
    );
  }
}
