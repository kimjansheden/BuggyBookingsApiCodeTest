# Dependency Injection (DI) & DRY

## DI Fix

BookingController bypassed DI through internal instantiation. Could not be influenced from outside. Created interfaces and register/inject in Program.cs.

## DRY

All overlap logic centralized in `BookingService`. One source of truth.
