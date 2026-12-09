import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { AdminLayout } from './layouts/admin-layout/admin-layout';
import { guestGuard } from './core/guards/guest-guard';

export const routes: Routes = [
    {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/authentication/login/login')
        .then(m => m.Login)
  },

  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./layouts/admin-layout/admin-layout')
        .then(m => m.AdminLayout),

    children: [

      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },

      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/dashboard/dashboard')
            .then(m => m.Dashboard)
      },

      {
        path: 'users',
        loadComponent: () =>
          import('./features/users/user-list/user-list')
            .then(m => m.UserList)
      },

      {
        path: 'users/create',
        loadComponent: () =>
          import('./features/users/user-create/user-create')
            .then(m => m.UserCreate)
      },

      {
        path: 'countries',
        loadComponent: () =>
          import('./features/masters/countries/countries')
            .then(c => c.Countries)
      },

      {
        path: 'states',
        loadComponent: () =>
          import('./features/masters/states/states')
            .then(s => s.States)
      },

      {
        path: 'cities',
        loadComponent: () =>
          import('./features/masters/cities/cities')
            .then(c => c.Cities)
      },

      {
        path: 'postal-codes',
        loadComponent: () =>
          import('./features/masters/postal-codes/postal-codes')
            .then(P => P.PostalCodes)
      },

      {
        path: 'gyms',
        loadComponent: () =>
          import('./features/gyms/gym-list/gym-list')
            .then(m => m.GymList)
      },

      {
        path: 'branches',
        loadComponent: () =>
          import('./features/branches/branch-list/branch-list')
            .then(m => m.BranchList)
      },

      {
        path: 'members',
        loadComponent: () =>
          import('./features/members/member/member')
            .then(m => m.Member)
      },

      {
        path: 'roles-permissions',
        data: {
          roles: ['SuperAdmin']
        },
        loadComponent: () =>
          import('./features/roles/role-management/role-management')
            .then(m => m.RoleManagement)
      },

      {
        path: 'attendance',
        loadComponent: () =>
          import('./features/attendance/attendance-dashboard/attendance-dashboard')
            .then(m => m.AttendanceDashboard)
      },
      {
        path: 'attendance/members',
        loadComponent: () =>
          import('./features/attendance/member-attendance/member-attendance')
            .then(m => m.MemberAttendance)
      },
      {
        path: 'attendance/employees',
        loadComponent: () =>
          import('./features/attendance/employee-attendance/employee-attendance')
            .then(m => m.EmployeeAttendance)
      },
      {
        path: 'membership-plans',
        loadComponent: () =>
          import('./features/membership-plans/membership-plan-list/membership-plan-list')
            .then(m => m.MembershipPlanList)
      },
      {
        path: 'membership-plans/create',
        loadComponent: () =>
          import('./features/membership-plans/membership-plan-form/membership-plan-form')
            .then(m => m.MembershipPlanForm)
      },
      {
        path: 'membership-plans/edit/:id',
        loadComponent: () =>
          import('./features/membership-plans/membership-plan-form/membership-plan-form')
            .then(m => m.MembershipPlanForm)
      },
      {
        path: 'workout-plans',
        loadComponent: () =>
          import('./features/workout-plans/workout-plan-list/workout-plan-list')
            .then(m => m.WorkoutPlanList)
      },
      {
        path: 'workout-plans/create',
        loadComponent: () =>
          import('./features/workout-plans/workout-plan-form/workout-plan-form')
            .then(m => m.WorkoutPlanForm)
      },
      {
        path: 'workout-plans/edit/:id',
        loadComponent: () =>
          import('./features/workout-plans/workout-plan-form/workout-plan-form')
            .then(m => m.WorkoutPlanForm)
      },
      {
        path: 'exercises',
        loadComponent: () =>
          import('./features/workout-plans/exercise-library/exercise-library')
            .then(m => m.ExerciseLibrary)
      },
      {
        path: 'assign-workout',
        loadComponent: () =>
          import('./features/workout-plans/assign-workout/assign-workout')
            .then(m => m.AssignWorkout)
      },
      {
        path: 'member-workouts',
        loadComponent: () =>
          import('./features/workout-plans/member-workout/member-workout')
            .then(m => m.MemberWorkout)
      },
      {
        path: 'payments',
        loadComponent: () =>
          import('./features/payments/payment-list/payment-list')
            .then(m => m.PaymentList)
      },
      {
        path: 'payments/create',
        loadComponent: () =>
          import('./features/payments/payment-create/payment-create')
            .then(m => m.PaymentCreate)
      },
      {
        path: 'expenses',
        loadComponent: () =>
          import('./features/expenses/expense-list/expense-list')
            .then(m => m.ExpenseList)
      },
      {
        path: 'reports',
        loadComponent: () =>
          import('./features/reports/reports/reports')
            .then(m => m.Reports)
      },
      {
        path: 'enquiries',
        loadChildren: () =>
          import('./features/enquiries/enquiry.routes')
            .then(m => m.ENQUIRY_ROUTES)
      }
    ]
  },

  {
  path: '',
  component: AdminLayout,
  canActivate: [authGuard],
  children: [
    {
      path: 'employees',
      data: {
        roles: ['SuperAdmin', 'Admin', 'BranchAdmin']
      },
      loadComponent: () =>
        import('./features/employees/employee-list/employee-list')
          .then(m => m.EmployeeList)
    }
  ]
},

  {
    path: '**',
    redirectTo: 'login'
  }
];
