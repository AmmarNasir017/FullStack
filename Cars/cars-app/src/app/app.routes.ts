import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Cars } from './cars/cars';
import { About } from './about/about';
import { Login } from './login/login';
import { PageNotFound } from './page-not-found/page-not-found';

export const routes: Routes = [
    {
        path: '', component: Home
    },
    {
        path: 'home', component: Home
    },
    {
        path: 'cars', component: Cars
    },
    {
        path: 'about', component: About
    },
    {
        path: 'login', component: Login
    },
    {
        path: '**', component: PageNotFound
    }
];
