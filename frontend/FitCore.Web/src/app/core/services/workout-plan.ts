import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

export interface WorkoutPlanExerciseInput {
  exerciseId: string;
  sets: number;
  reps: number;
  restSeconds: number;
  targetWeightKg?: number | null;
  sortOrder: number;
  instructions?: string | null;
}

export interface WorkoutPlanDayInput {
  dayNumber: number;
  dayName: string;
  notes?: string | null;
  exercises: WorkoutPlanExerciseInput[];
}

export interface WorkoutPlanDto {
  id: string;
  gymId: string;
  branchId?: string | null;
  name: string;
  code: string;
  description?: string | null;
  durationInWeeks: number;
  level: string;
  goal: string;
  isActive: boolean;
  days: WorkoutPlanDayDto[];
}

export interface WorkoutPlanDayDto {
  id?: string;
  dayNumber: number;
  dayName: string;
  notes?: string | null;
  exercises: WorkoutPlanExerciseDto[];
}

export interface WorkoutPlanExerciseDto {
  id?: string;
  exerciseId: string;
  exerciseName: string;
  sets: number;
  reps: number;
  restSeconds: number;
  targetWeightKg?: number | null;
  sortOrder: number;
  instructions?: string | null;
}

export interface ExerciseDto {
  id: string;
  gymId: string;
  branchId?: string | null;
  name: string;
  code: string;
  category: string;
  muscleGroup: string;
  equipment?: string | null;
  instructions?: string | null;
  videoUrl?: string | null;
  isActive: boolean;
}

export interface ExerciseRequest {
  gymId?: string | null;
  branchId?: string | null;
  name: string;
  code: string;
  category: string;
  muscleGroup: string;
  equipment?: string | null;
  instructions?: string | null;
  videoUrl?: string | null;
}

export interface WorkoutPlanRequest {
  gymId?: string | null;
  branchId?: string | null;
  name: string;
  code: string;
  description?: string | null;
  durationInWeeks: number;
  level: string;
  goal: string;
  days: WorkoutPlanDayInput[];
}

export interface MemberWorkoutPlanDto {
  id: string;
  memberId: string;
  memberName: string;
  workoutPlanId: string;
  workoutPlanName: string;
  trainerId: string;
  startDate: string;
  endDate: string;
  status: string;
  notes?: string | null;
}

export interface MemberWorkoutSessionDto {
  id: string;
  scheduledDate: string;
  dayNumber: number;
  status: string;
  startedAtUtc?: string | null;
  completedAtUtc?: string | null;
  durationMinutes?: number | null;
  notes?: string | null;
  exercises: MemberExerciseLogDto[];
}

export interface MemberExerciseLogDto {
  id: string;
  exerciseId: string;
  exerciseName: string;
  status: string;
  notes?: string | null;
  sets: MemberExerciseSetLogDto[];
}

export interface MemberExerciseSetLogDto {
  id: string;
  setNumber: number;
  targetReps: number;
  actualReps: number;
  weightKg?: number | null;
  durationSeconds?: number | null;
  isCompleted: boolean;
}


@Injectable({
  providedIn: 'root',
})
export class WorkoutPlan {
  private readonly http = inject(HttpClient);

  private readonly baseUrl =
    environment.apiUrl.replace(/\/$/, '').endsWith('/api')
      ? environment.apiUrl.replace(/\/$/, '')
      : `${environment.apiUrl.replace(/\/$/, '')}/api`;

  private readonly plansUrl = `${this.baseUrl}/workout-plans`;
  private readonly exercisesUrl = `${this.baseUrl}/exercises`;
  private readonly memberUrl = `${this.baseUrl}/member-workouts`;

  getPlans(
    includeInactive = false,
    gymId?: string,
    branchId?: string
  ): Observable<WorkoutPlanDto[]> {
    let params = new HttpParams()
      .set('includeInactive', includeInactive);

    if (gymId) params = params.set('gymId', gymId);
    if (branchId) params = params.set('branchId', branchId);

    return this.http.get<WorkoutPlanDto[]>(this.plansUrl, { params });
  }

  getPlan(id: string): Observable<WorkoutPlanDto> {
    return this.http.get<WorkoutPlanDto>(`${this.plansUrl}/${id}`);
  }

  createPlan(request: WorkoutPlanRequest): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(this.plansUrl, request);
  }

  updatePlan(id: string, request: WorkoutPlanRequest): Observable<void> {
    return this.http.put<void>(`${this.plansUrl}/${id}`, {
      branchId: request.branchId,
      name: request.name,
      code: request.code,
      description: request.description,
      durationInWeeks: request.durationInWeeks,
      level: request.level,
      goal: request.goal,
      days: request.days
    });
  }

  changePlanStatus(id: string, isActive: boolean): Observable<void> {
    return this.http.patch<void>(`${this.plansUrl}/${id}/status`, {
      isActive
    });
  }

  getExercises(
    includeInactive = false,
    search?: string,
    gymId?: string,
    branchId?: string
  ): Observable<ExerciseDto[]> {
    let params = new HttpParams()
      .set('includeInactive', includeInactive);

    if (search) params = params.set('search', search);
    if (gymId) params = params.set('gymId', gymId);
    if (branchId) params = params.set('branchId', branchId);

    return this.http.get<ExerciseDto[]>(this.exercisesUrl, { params });
  }

  createExercise(request: ExerciseRequest): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(this.exercisesUrl, request);
  }

  updateExercise(id: string, request: ExerciseRequest): Observable<void> {
    return this.http.put<void>(`${this.exercisesUrl}/${id}`, {
      name: request.name,
      code: request.code,
      category: request.category,
      muscleGroup: request.muscleGroup,
      equipment: request.equipment,
      instructions: request.instructions,
      videoUrl: request.videoUrl
    });
  }

  getAssignments(memberId?: string): Observable<MemberWorkoutPlanDto[]> {
    let params = new HttpParams();
    if (memberId) params = params.set('memberId', memberId);

    return this.http.get<MemberWorkoutPlanDto[]>(
      `${this.memberUrl}/assignments`, { params }
    );
  }

  assignPlan(request: {
    gymId?: string;
    branchId?: string;
    memberId: string;
    workoutPlanId: string;
    startDate: string;
    trainerId: string;
    notes?: string;
  }): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(
      `${this.memberUrl}/assign`, request
    );
  }

  getSessions(
    assignmentId: string,
    fromDate?: string,
    toDate?: string
  ): Observable<MemberWorkoutSessionDto[]> {
    let params = new HttpParams();

    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);

    return this.http.get<MemberWorkoutSessionDto[]>(
      `${this.memberUrl}/assignments/${assignmentId}/sessions`,
      { params }
    );
  }

  startSession(sessionId: string): Observable<void> {
    return this.http.post<void>(
      `${this.memberUrl}/sessions/${sessionId}/start`, {}
    );
  }

  saveSession(
    sessionId: string,
    request: {
      notes?: string;
      durationMinutes?: number;
      exercises: {
        exerciseId: string;
        status: string;
        notes?: string;
        sets: {
          setNumber: number;
          targetReps: number;
          actualReps: number;
          weightKg?: number | null;
          durationSeconds?: number | null;
          isCompleted: boolean;
        }[];
      }[];
    }
  ): Observable<void> {
    return this.http.put<void>(
      `${this.memberUrl}/sessions/${sessionId}`, request
    );
  }

  finishSession(
    sessionId: string,
    skipped = false,
    notes?: string
  ): Observable<void> {
    return this.http.post<void>(
      `${this.memberUrl}/sessions/${sessionId}/finish`,
      { skipped, notes }
    );
  }
}
