import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../core/services/auth';
import { AdminLayout } from './admin-layout';

describe('AdminLayout', () => {
  let component: AdminLayout;
  let fixture: ComponentFixture<AdminLayout>;
  let auth: { logout: ReturnType<typeof vi.fn> };
  let router: Router;

  beforeEach(async () => {
    auth = { logout: vi.fn() };
    await TestBed.configureTestingModule({
      imports: [AdminLayout],
      providers: [
        { provide: AuthService, useValue: auth },
        provideRouter([])
      ]
    }).compileComponents();
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(AdminLayout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('creates and logs out to the public home page', () => {
    expect(component).toBeTruthy();
    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Dashboard');
    expect(text).toContain('Products');
    expect(text).toContain('Categories');
    expect(text).toContain('Inventory');
    expect(text).toContain('Orders');
    expect(fixture.nativeElement.querySelector('router-outlet')).toBeTruthy();
    const links = fixture.nativeElement.querySelectorAll(
      'a'
    ) as NodeListOf<HTMLAnchorElement>;
    expect(Array.from(links, link => link.getAttribute('href')))
      .toContain('/admin/inventory');
    expect(Array.from(links, link => link.getAttribute('href')))
      .toContain('/admin/orders');

    component.logout();
    expect(auth.logout).toHaveBeenCalledOnce();
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
