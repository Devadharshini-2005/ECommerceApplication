import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../core/services/auth';
import { CartService } from '../../core/services/cart.service';
import { of } from 'rxjs';
import { CustomerLayout } from './customer-layout';

describe('CustomerLayout', () => {
  let component: CustomerLayout;
  let fixture: ComponentFixture<CustomerLayout>;
  let auth: { logout: ReturnType<typeof vi.fn> };
  let router: Router;

  beforeEach(async () => {
    auth = { logout: vi.fn() };
    await TestBed.configureTestingModule({
      imports: [CustomerLayout],
      providers: [
        { provide: AuthService, useValue: auth },
        {
          provide: CartService,
          useValue: {
            cart$: of({ cartId: 1, items: [], totalItems: 0, totalAmount: 0 }),
            getCart: vi.fn(() => of({ cartId: 1, items: [], totalItems: 0, totalAmount: 0 }))
          }
        },
        provideRouter([])
      ]
    }).compileComponents();
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(CustomerLayout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('creates and logs out to the public home page', () => {
    expect(component).toBeTruthy();
    component.logout();
    expect(auth.logout).toHaveBeenCalledOnce();
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
