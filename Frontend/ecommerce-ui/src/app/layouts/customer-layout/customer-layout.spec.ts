import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../core/services/auth';
import { CartService } from '../../core/services/cart.service';
import { Observable, of } from 'rxjs';
import { Cart } from '../../models/cart.model';
import { CustomerLayout } from './customer-layout';

describe('CustomerLayout', () => {
  let component: CustomerLayout;
  let fixture: ComponentFixture<CustomerLayout>;
  let auth: { logout: ReturnType<typeof vi.fn> };
  let cartService: {
    cart$: Observable<Cart>;
    getCart: ReturnType<typeof vi.fn>;
  };
  let router: Router;

  beforeEach(async () => {
    auth = { logout: vi.fn() };
    const cart = { cartId: 1, items: [], totalItems: 3, totalAmount: 0 };
    cartService = {
      cart$: of(cart),
      getCart: vi.fn(() => of(cart))
    };
    await TestBed.configureTestingModule({
      imports: [CustomerLayout],
      providers: [
        { provide: AuthService, useValue: auth },
        { provide: CartService, useValue: cartService },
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
    expect(cartService.getCart).toHaveBeenCalledOnce();
    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Dashboard');
    expect(text).toContain('Products');
    expect(text).toContain('Categories');
    expect(text).toContain('Cart');
    expect(text).toContain('(3)');
    expect(text).toContain('Orders');
    expect(fixture.nativeElement.querySelector('router-outlet')).toBeTruthy();
    const links = fixture.nativeElement.querySelectorAll(
      'a'
    ) as NodeListOf<HTMLAnchorElement>;
    expect(Array.from(links, link => link.getAttribute('href')))
      .toContain('/customer/orders');

    component.logout();
    expect(auth.logout).toHaveBeenCalledOnce();
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
