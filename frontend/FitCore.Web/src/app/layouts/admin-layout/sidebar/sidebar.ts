import { Component, EventEmitter, inject, Input, Output } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/services/auth';

interface SubMenuItem {
  title: string;
  route: string;
}
interface MenuItem {
  title: string;
  route: string;
  icon: string;
  roles: string[];
  children?: SubMenuItem[];
}
@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
})
export class Sidebar {

  @Input() isOpen = false;
  @Output() navigate = new EventEmitter<void>();

  private authService = inject(AuthService);

  expandedMenus: string[] = [];
   // Define which roles can access each menu.
  private readonly allMenus: MenuItem[] = [
    {
      title: 'Dashboard',
      route: '/dashboard',
      icon: '▦',
      roles: [
        'SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin',
        'Receptionist', 'Accountant', 'HRManager',
        'Trainer', 'Member'
      ]
    },
    {
      title: 'Gym Management',
      route: '/gyms',
      icon: '🏢',
      roles: ['SuperAdmin']
    },
    {
      title: 'Branch Management',
      route: '/branches',
      icon: '🏬',
      roles: ['SuperAdmin', 'Admin', 'GymAdmin']
    },
    {
      title: 'User Management',
      route: '/users',
      icon: '👥',
      roles: ['SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin']
    },
    {
      title: 'Masters',
      route: '/masters',
      icon: '📚',
      roles: ['SuperAdmin'],
      children: [
        { title: 'Country', route: '/countries' },
        { title: 'State', route: '/states' },
        { title: 'City', route: '/cities' },
        { title: 'Postal Code', route: '/postal-codes' }
      ]
    },
    {
      title: 'Roles & Permissions',
      route: '/roles-permissions',
      icon: '🔐',
      roles: ['SuperAdmin']
    },
    {
      title: 'Employees',
      route: '/employees',
      icon: '🧑‍💼',
      roles: ['SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin', 'HRManager']
    },
    {
      title: 'Members',
      route: '/members',
      icon: '👤',
      roles: [
        'SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin', 'Receptionist'
      ]
    },
    {
      title: 'My Members',
      route: '/my-members',
      icon: '👥',
      roles: ['Trainer']
    },
    {
      title: 'Attendance',
      route: '/attendance',
      icon: '📅',
      roles: [
        'SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin',
        'Receptionist', 'HRManager', 'Trainer'
      ]
    },
    {
      title: 'Membership Plans',
      route: '/membership-plans',
      icon: '📋',
      roles: ['SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin', 'Receptionist']
    },
    {
      title: 'My Membership',
      route: '/my-membership',
      icon: '📋',
      roles: ['Member']
    },
    {
      title: 'Workout Plans',
      route: '/workout-plans',
      icon: '💪',
      roles: ['SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin', 'Trainer', 'Member']
    },
    {
      title: 'Payments',
      route: '/payments',
      icon: '💳',
      roles: [
        'SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin',
        'Receptionist', 'Accountant'
      ]
    },
    {
      title: 'My Payments',
      route: '/my-payments',
      icon: '💳',
      roles: ['Member']
    },
    {
      title: 'Expenses',
      route: '/expenses',
      icon: '💰',
      roles: ['SuperAdmin', 'Admin', 'GymAdmin', 'Accountant']
    },
    {
      title: 'Reports',
      route: '/reports',
      icon: '📊',
      roles: [
        'SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin', 'Accountant', 'HRManager'
      ]
    },
    {
      title: 'HR Reports',
      route: '/hr-reports',
      icon: '📊',
      roles: ['HRManager']
    },
    {
      title: 'My Profile',
      route: '/my-profile',
      icon: '👤',
      roles: ['Member']
    },
    {
      title: 'My Attendance',
      route: '/my-attendance',
      icon: '📅',
      roles: ['Member']
    },
    {
      title: 'Settings',
      route: '/settings',
      icon: '⚙',
      roles: ['SuperAdmin', 'Admin', 'GymAdmin', 'BranchAdmin']
    }
  ];
  private router = inject(Router);
  expandedMenu = 'master';

  get menuItems(): MenuItem[] {
    const userRoles = this.authService.getRoles()
      .map(role => role.toLowerCase());

    return this.allMenus.filter(menu =>
      menu.roles.some(role => userRoles.includes(role.toLowerCase()))
    );
  }

  toggleSubMenu(title: string): void {
    if (this.expandedMenus.includes(title)) {
      this.expandedMenus = this.expandedMenus.filter(x => x !== title);
    } else {
      this.expandedMenus = [...this.expandedMenus, title];
    }
  }

  isExpanded(title: string): boolean {
    return this.expandedMenus.includes(title);
  }

  isChildActive(menu: MenuItem): boolean {
    return menu.children?.some(child =>
      this.router.isActive(child.route, {
        paths: 'exact',
        queryParams: 'ignored',
        fragment: 'ignored',
        matrixParams: 'ignored'
      })
    ) ?? false;
  }

  get userName(): string {
    return this.authService.getFullName()
      || this.authService.getFullName()
      || 'User';
  }

  get userRole(): string {
    return this.authService.getRoles()[0];
  }

  get userInitials(): string {
    const name = this.userName
      .split(' ')
      .filter(x => x.length > 0);

    return name
      .slice(0, 2)
      .map(x => x.charAt(0).toUpperCase())
      .join('');
  }

  toggleMenu(menu: string): void {
    this.expandedMenu =
      this.expandedMenu === menu ? '' : menu;
  }

  closeSidebar(): void {
    this.navigate.emit();
  }
   onNavigate(): void {
    this.navigate.emit();
  }
}
