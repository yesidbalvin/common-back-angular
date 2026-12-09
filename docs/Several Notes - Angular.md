FE
formulario, submit, que pasa? => HTML -> Component -> Service(Injected) -> Call HTTP
Errores -> Interceptors (middleware) -> Errors
ZOD -> FLuentValidation
Dropdown -> Filtrar a demanda
Angular Signal ->  object links Interfaz grafica - Code Behind
-------------------------



It is a typescript-based front-end framework. 
It targets user and server. 
Its primary function is to design single-page applicacions.
Common architecture for developers, create large, maintainable applications.

1. Why were client-side frameworks like Angular introduced?
Solve issues for handling data. Before it was JQuery
Divide code into smaller pieces, components.

2. How does an Angular application work?
angular.json -> All configurations of the app.
main.ts -> Entry point of the application. Creates a browser environment for the application to run.
app.module.ts -> Contains declarations of all components.
app.component.ts -> Interacts with the webpage and serves data to it.
	Selector
	Template/TemplateURL
	StylesURL
index.html -> Calls the root component that is app-root. ( root is in app.components.ts)

3. What are some of the advantages of Angular over other frameworks?
Routing, state management, rxjs library and http services straight.
Declarative UI -> HTML is declarative language
Long term Google support

4. What are the advantages of Angular over React?
Bidirectional data binding
Dependency Injection
Use in mobile and web
A wide range of tools, libraries, frameworks, plugins.
Supports TypeScript

5. List out differences between AngularJS and Angular?
Angular JS -> MVC, Angular -> Components(Directives predefined template)
AJS -> Javascript, A -> TypeScript
AJS -> Does not support mobile, A -> All popular mobile browsers
AJS -> Larger applications tedious, A -> Better structure
AJS -> remember ng-directive for, A ->  Binding is using "[]" and event binding "()"

6. How are Angular expressions different from JavaScript expressions?
Angular expressions allow us to write Javascript in HTML, are evaluated against local scope
JS expressions are against global window.

7. What are Single Page Applications (SPA)?
Web based applications that only need to be loaded once
It does not load new HTML pages to display the content of the new page, but rather generates it dynamically. 

8. What are templates in Angular?
A kind of HTML that instructs ANgular how to display a componnent
Inline
Linked

9. What are directives in Angular?
Create one directive when having a common functionality, import the directive to components.
Component Directives -> @Component, These have view, stylesheet and selector property
Structural Directives -> Manipulate DOM elements, *ngIf, *ngFor etc
Attribute Directives -> Change look and behaviour of a DOM element. 

10. Explain Components, Modules and Services in Angular
Components -> Building blocks, controls part of the UI. @Component
	Template -> view for component
	StyleSheet -> look and feel
	Class -> Business Logic
Module -> Is a place where we can group components, directives, services and pipes.
	Root Module -> Only one root module
	Feature Module -> one or more feature module
Services -> Objects get instantiated only once during the lifetime of an application

11. What is the scope?
Object that refers to the application model. Context in which expressions can be executed. Aids in the propagarion of various events and the monitoring of expressions.

12. What is data binding in Angular?
Communication between DOM and component. 
Property -> Connect a DOM element's property to a field that is a declared propery in Typescript. Angular transforms string interpolation into propery binding.
Event -> Responds to DOM events (Mouse, click)

13. What is two way data binding in Angular?
Data sharing between a component class and its template is referred to as two-way data binding.

14. What are Decorators and their types in Angular?
Methods or design patterns labaled with @. They enable the modification of a service, directive, or filter before it is utilized. 
Provides configuration metadata that specifies how a component, class or method should be processed, constructed and used at runtime.
Method
Class - Indicates to Angular that it is a component or module
Parameter
Property

15. What are annotations in Angular ?
Are merely metadata that is set on a class to reflect the metadata library. 

16. What are pure Pipes?
These are pipelines that only employ pure functions. 

17. What are impure pipes?
Angular calls an impure pipe for each change detection cycle, independent of the change in the input fields.

18. What is Pipe transform Interface in Angular?
An interface used by pipes to accomplish a transformation. 

----------------------------------------------------------------

Component
Class
Template
CSS - Styles
Each component controls a section of the user interface

Standalone components
Services, Typescript classes, expose reusable functionality
Routes. Organize the app into multiple views or pages, navigation
Signals, modern angular, provides a single and powerful way to declare reactive state, letting angular know when to refresh the screen.


--------------------------------------------------------------------

NodeJs
AngularCLI -> npm install -g @angular/cli
Visual Studio Code
Angular extension for VSCode - Angular Language Service
Create component ANG CLI -> ng generate component catalog --type=component //Include component in 
the naming convention
	simplyfing way -> ng g c <component_name> --type=component

Create services -> ng g service <service_name> --type=service

-----------------------------------
TypeScript Feature
Static typing - let birthDate: date; let age?: number; //make age Optional
Interfaces - let fluffy: ICat
Class properties  
Public/Private accessibility - class members are public by default


Component Lifecycle Hooks
Once
	OnInit
	AfterContentInit
	AfterViewInit
	OnDestroy

When Input Data Changes
	OnChanges
	DoCkech
	AfterContentChecked
	AfterViewChecked


Change Detection
	Mouse click events
	Mouse Move events
	Keypress events
	Input/change events
	Router/Navigation events
	Form related events

Will not change detection automatically
	setTimeout
	setInterval
	Promises
	API Response

 

 -----------------------------

Authorization/Authentication

Angular authorization is best implemented using:

	JWT tokens for identity and roles
	Signal‑based auth services
	Functional route guards for role‑based access
	HTTP interceptors for secure API calls
	Refresh tokens for long‑lived sessions

--------------------------------

Why Services are needed?
Encapsulation
Code Reuse
Separation of Concerns
Dependency Injection

