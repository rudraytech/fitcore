import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ExerciseDto, WorkoutPlan } from '../../../core/services/workout-plan';

@Component({
  selector: 'app-exercise-library',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './exercise-library.html',
  styleUrl: './exercise-library.scss',
})
export class ExerciseLibrary implements OnInit {
  private readonly service = inject(WorkoutPlan);

  exercises: ExerciseDto[] = [];
  search = '';
  errorMessage = '';
  loading = false;

  model = {
    name: '',
    code: '',
    category: 'Strength',
    muscleGroup: '',
    equipment: '',
    instructions: '',
    videoUrl: ''
  };

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.service.getExercises(true, this.search).subscribe({
      next: result => {
        this.exercises = result;
        this.loading = false;
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to load exercises.';
        this.loading = false;
      }
    });
  }

  create(): void {
    if (!this.model.name.trim() || !this.model.code.trim() ||
        !this.model.muscleGroup.trim()) {
      this.errorMessage = 'Name, code and muscle group are required.';
      return;
    }

    this.service.createExercise(this.model).subscribe({
      next: () => {
        this.model = {
          name: '', code: '', category: 'Strength',
          muscleGroup: '', equipment: '',
          instructions: '', videoUrl: ''
        };
        this.errorMessage = '';
        this.load();
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to create exercise.';
      }
    });
  }
}
