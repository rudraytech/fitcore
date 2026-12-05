import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { WorkoutPlan, WorkoutPlanDto } from '../../../core/services/workout-plan';

@Component({
  selector: 'app-workout-plan-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './workout-plan-list.html',
  styleUrl: './workout-plan-list.scss',
})
export class WorkoutPlanList implements OnInit {
   private readonly service = inject(WorkoutPlan);

  plans: WorkoutPlanDto[] = [];
  loading = false;
  searchText = '';
  statusFilter = 'all';
  errorMessage = '';

  ngOnInit(): void {
    this.loadPlans();
  }

  loadPlans(): void {
    this.loading = true;
    this.errorMessage = '';

    this.service.getPlans(true).subscribe({
      next: result => {
        this.plans = result;
        this.loading = false;
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to load workout plans.';
        this.loading = false;
      }
    });
  }

  get filteredPlans(): WorkoutPlanDto[] {
    const search = this.searchText.trim().toLowerCase();

    return this.plans.filter(plan => {
      const matchesSearch =
        !search ||
        plan.name.toLowerCase().includes(search) ||
        plan.code.toLowerCase().includes(search) ||
        plan.goal.toLowerCase().includes(search);

      const matchesStatus =
        this.statusFilter === 'all' ||
        (this.statusFilter === 'active' && plan.isActive) ||
        (this.statusFilter === 'inactive' && !plan.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  get activeCount(): number {
    return this.plans.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.plans.length - this.activeCount;
  }

  toggleStatus(plan: WorkoutPlanDto): void {
    const nextStatus = !plan.isActive;

    this.service.changePlanStatus(plan.id, nextStatus).subscribe({
      next: () => {
        plan.isActive = nextStatus;
      },
      error: error => {
        this.errorMessage =
          error?.error?.message ?? 'Unable to update plan status.';
      }
    });
  }
}
