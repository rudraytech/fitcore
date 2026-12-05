import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ExerciseDto, WorkoutPlan, WorkoutPlanDayInput } from '../../../core/services/workout-plan';

interface EditorExercise {
  exerciseId: string;
  sets: number;
  reps: number;
  restSeconds: number;
  targetWeightKg: number | null;
  sortOrder: number;
  instructions: string;
}

interface EditorDay {
  dayNumber: number;
  dayName: string;
  notes: string;
  exercises: EditorExercise[];
}


@Component({
  selector: 'app-workout-plan-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './workout-plan-form.html',
  styleUrl: './workout-plan-form.scss',
})
export class WorkoutPlanForm implements OnInit {
  private readonly service = inject(WorkoutPlan);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  id: string | null = null;
  loading = false;
  saving = false;
  errorMessage = '';

  exercises: ExerciseDto[] = [];

  model = {
    gymId: '',
    branchId: '',
    name: '',
    code: '',
    description: '',
    durationInWeeks: 4,
    level: 'Beginner',
    goal: 'General Fitness'
  };

  days: EditorDay[] = [];

  readonly weekDays = [
    { number: 1, name: 'Monday' },
    { number: 2, name: 'Tuesday' },
    { number: 3, name: 'Wednesday' },
    { number: 4, name: 'Thursday' },
    { number: 5, name: 'Friday' },
    { number: 6, name: 'Saturday' },
    { number: 7, name: 'Sunday' }
  ];

  ngOnInit(): void {
    this.id = this.route.snapshot.paramMap.get('id');

    this.service.getExercises(false).subscribe({
      next: result => this.exercises = result,
      error: () => this.errorMessage = 'Unable to load exercise library.'
    });

    if (this.id) {
      this.loadPlan(this.id);
    } else {
      this.addDay(1);
    }
  }

  loadPlan(id: string): void {
    this.loading = true;

    this.service.getPlan(id).subscribe({
      next: plan => {
        this.model = {
          gymId: plan.gymId,
          branchId: plan.branchId ?? '',
          name: plan.name,
          code: plan.code,
          description: plan.description ?? '',
          durationInWeeks: plan.durationInWeeks,
          level: plan.level,
          goal: plan.goal
        };

        this.days = plan.days.map(day => ({
          dayNumber: day.dayNumber,
          dayName: day.dayName,
          notes: day.notes ?? '',
          exercises: day.exercises.map(exercise => ({
            exerciseId: exercise.exerciseId,
            sets: exercise.sets,
            reps: exercise.reps,
            restSeconds: exercise.restSeconds,
            targetWeightKg: exercise.targetWeightKg ?? null,
            sortOrder: exercise.sortOrder,
            instructions: exercise.instructions ?? ''
          }))
        }));

        this.loading = false;
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to load workout plan.';
        this.loading = false;
      }
    });
  }

  addDay(dayNumber?: number): void {
    const number = dayNumber ?? this.nextAvailableDay();

    if (number < 1 || number > 7 ||
        this.days.some(x => x.dayNumber === number)) {
      return;
    }

    const day = this.weekDays.find(x => x.number === number);

    this.days.push({
      dayNumber: number,
      dayName: day?.name ?? `Day ${number}`,
      notes: '',
      exercises: []
    });

    this.days.sort((a, b) => a.dayNumber - b.dayNumber);
  }

  removeDay(index: number): void {
    this.days.splice(index, 1);
  }

  addExercise(day: EditorDay): void {
    day.exercises.push({
      exerciseId: '',
      sets: 3,
      reps: 12,
      restSeconds: 60,
      targetWeightKg: null,
      sortOrder: day.exercises.length + 1,
      instructions: ''
    });
  }

  removeExercise(day: EditorDay, index: number): void {
    day.exercises.splice(index, 1);
    day.exercises.forEach((x, i) => x.sortOrder = i + 1);
  }

  save(): void {
  this.errorMessage = '';

  if (!this.model.name.trim() || !this.model.code.trim()) {
    this.errorMessage = 'Plan name and code are required.';
    return;
  }

  if (!this.days.length) {
    this.errorMessage = 'Add at least one workout day.';
    return;
  }

  if (this.days.some(day =>
    day.exercises.length === 0 ||
    day.exercises.some(x =>
      !x.exerciseId ||
      x.sets < 1 ||
      x.reps < 1 ||
      x.restSeconds < 0
    )
  )) {
    this.errorMessage =
      'Each workout day needs valid exercises, sets and reps.';
    return;
  }

  const payload: WorkoutPlanDayInput[] = this.days.map(day => ({
    dayNumber: day.dayNumber,
    dayName: day.dayName,
    notes: day.notes,
    exercises: day.exercises.map((exercise, index) => ({
      exerciseId: exercise.exerciseId,
      sets: Number(exercise.sets),
      reps: Number(exercise.reps),
      restSeconds: Number(exercise.restSeconds),
      targetWeightKg: exercise.targetWeightKg,
      sortOrder: index + 1,
      instructions: exercise.instructions
    }))
  }));

  const request = {
    gymId: this.model.gymId || undefined,
    branchId: this.model.branchId || undefined,
    name: this.model.name.trim(),
    code: this.model.code.trim(),
    description: this.model.description,
    durationInWeeks: Number(this.model.durationInWeeks),
    level: this.model.level,
    goal: this.model.goal,
    days: payload
  };

  this.saving = true;

  if (this.id) {
    // Update existing workout plan
    this.service.updatePlan(this.id, request).subscribe({
      next: () => {
        this.saving = false;
        this.router.navigate(['/workout-plans']);
      },
      error: (error) => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to update workout plan.';
      }
    });
  } else {
    // Create new workout plan
    this.service.createPlan(request).subscribe({
      next: () => {
        this.saving = false;
        this.router.navigate(['/workout-plans']);
      },
      error: (error) => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to create workout plan.';
      }
    });
  }
}

  private nextAvailableDay(): number {
    return this.weekDays.find(
      day => !this.days.some(existing => existing.dayNumber === day.number)
    )?.number ?? 0;
  }
  isDayAlreadyAdded(dayNumber: number): boolean {
  return this.days.some(
    day => day.dayNumber === dayNumber
  );
}
}
