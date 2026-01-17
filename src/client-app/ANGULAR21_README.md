Angular 21 Features — Overview, Implementation Plan, and Learning Tasks

Goal

- Introduce key Angular 21 features and map them to concrete, hands-on tasks we'll implement in this repository.
- Teach each feature as we implement it so you can learn by doing.

Summary of Features (short)

1. Standalone Ecosystem — ergonomic standalone components, directives, and pipes.
2. Signals & Reactivity — first-class reactive primitives for local component state.
Angular 21 Features — Detailed Reference, Examples, and Resources

This file explains the Angular 21 features we'll implement, with short descriptions, example code or syntax, and links to authoritative resources so you can learn while we make the changes in this repo.

Format for each feature
- Description: What it is and why it matters.
- Example / Syntax: Minimal code snippet or CLI command you can run.
- Resources: Links to official docs and guides.

1) Standalone Components, Directives & Pipes
Description: Standalone APIs remove the mandatory NgModule boilerplate. Components, directives, and pipes can be declared with `standalone: true` and imported directly where needed.
Example / Syntax:
```ts
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'hello-standalone',
  standalone: true,
  imports: [CommonModule],
  template: `<p>Hello standalone!</p>`
})
export class HelloStandalone {}
```
Resources:
- Standalone components guide: https://angular.io/guide/standalone-components

2) Signals & Reactivity
Description: Signals are first-class, fine-grained reactive primitives for local component state and derived computations. They provide simpler, faster reactivity than classic RxJS patterns for component-local logic.
Example / Syntax:
```ts
import { Component, computed, signal } from '@angular/core';

@Component({ standalone: true, template: `{{ fullName() }}` })
export class SignalExample {
  first = signal('Jane');
  last = signal('Developer');
  fullName = computed(() => `${this.first()} ${this.last()}`);
}
```
Resources:
- Signals guide: https://angular.io/guide/signals
- Deep-dive blog post: https://blog.angular.io (search "signals")

3) Compiler Optimizations
Description: Angular 21 brings further compiler improvements: smaller generated code, faster incremental rebuilds, and more efficient tree-shaking.
Example / Syntax:
- Use `ng build --configuration=production` to get the optimized output.
- Keep TypeScript and Angular versions aligned for best compiler results.
Resources:
- Angular compiler docs: https://angular.io/guide/angular-compiler

4) Build Tooling (CLI, esbuild, caching)
Description: Improvements in CLI and build tooling reduce CI times and local rebuild latency by better caching and optional esbuild integration for faster transforms.
Example / Syntax:
- `ng build --configuration=production`
- Use `ng config` to tune CLI cache and builders.
Resources:
- CLI configuration: https://angular.io/cli

5) Zone-less Improvements
Description: Angular continues to improve zone-less operation so apps can opt out of Zone.js for potentially better perf and more control over change detection.
Example / Syntax:
- To run without `zone.js`, remove `zone.js` import from `polyfills.ts` and adapt change detection to `signals` or `ApplicationRef.tick()` as needed.
Resources:
- Zone-less migration notes: https://angular.io/guide/zone

6) SSR & Hydration (Angular Universal)
Description: Improved SSR and hydration support reduces time to interactive by server-rendering HTML and hydrating on the client.
Example / Syntax:
```bash
ng add @nguniversal/express-engine
npm run build:ssr
npm run serve:ssr
```
Resources:
- Angular Universal guide: https://angular.io/guide/universal

7) Router Enhancements
Description: Router ergonomics and improved lazy-loading/preloading strategies make routes simpler to declare and more flexible in performance tuning.
Example / Syntax:
```ts
// lazy route (standalone)
{ path: 'feature', loadComponent: () => import('./feature/feature.component').then(m => m.FeatureComponent) }

// Preload strategy (in AppRoutingModule)
RouterModule.forRoot(routes, { preloadingStrategy: PreloadAllModules })
```
Resources:
- Router guide: https://angular.io/guide/router

8) Typed Reactive Forms
Description: Stronger typing for reactive forms improves developer experience and catch errors at compile time.
Example / Syntax:
```ts
import { FormControl, FormGroup } from '@angular/forms';

type Profile = { name: string; age: number };
const profileForm = new FormGroup<{ name: FormControl<string>; age: FormControl<number> }>({
  name: new FormControl(''),
  age: new FormControl(0),
});
```
Resources:
- Reactive forms guide: https://angular.io/guide/reactive-forms

9) Diagnostics & DX
Description: Better compiler diagnostics, clearer error messages, and richer CLI help make upgrading and debugging easier.
Example / Syntax:
- Use `ng update` and `ng config` and follow migration prompts: `npx @angular/cli@latest update`.
Resources:
- `ng update` docs: https://update.angular.io/

10) Testing Improvements
Description: Faster test startup, improved harnesses (ComponentHarness) and better isolation patterns for component tests.
Example / Syntax:
```ts
import { TestBed } from '@angular/core/testing';
import { AppComponent } from './app.component';

beforeEach(async () => {
  await TestBed.configureTestingModule({ imports: [AppComponent] }).compileComponents();
});
```
Resources:
- Testing guide: https://angular.io/guide/testing

11) Styling & CSS (component CSS, @use)
Description: Move away from legacy `@import` Sass in favor of `@use` and module-aware Sass; better scoping and CSS module workflows.
Example / Syntax:
```scss
// recommended
@use '@material/web/tokens' as tokens;
:root {
  color: tokens.$md-sys-color-on-surface;
}
```
Resources:
- Sass migration docs: https://sass-lang.com/d/import
- Material Web: https://github.com/material-components/material-web

12) Angular CLI & Material Ecosystem
Description: New CLI ergonomics, generators and Angular Material updates improve productivity and ensure Material compatibility.
Resources:
- Angular CLI: https://angular.io/cli
- Angular Material: https://material.angular.io/

Next steps (suggested order)
- Signals demo in `HomeComponent` (small, low-risk change). I can add code and notes.
- Typed reactive form example.
- Router lazy route and preloading example.
- Add a small test using the harness.

Permissions & workflow
- I will implement one feature at a time, push edits to the repository, and explain each change with a short teaching note. After each change, please run `npm install` and `npm start` (or `ng build`) and paste any errors if they appear.

If you want I can start by adding the Signals example to `HomeComponent` and explain it step-by-step. Proceed? 
