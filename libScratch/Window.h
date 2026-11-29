#pragma once
#include <SFML/System/Vector2.hpp>

#ifdef __cplusplus
extern "C" {
#endif

void __cdecl create_window(const char* title);
void __cdecl start_app();

double __cdecl sensing_timer();
void __cdecl sensing_reset_timer();
double __cdecl global_timer();

int __cdecl sensing_mouse_x();
int __cdecl sensing_mouse_y();

void __cdecl mouse_position(sf::Vector2<int>&);

#ifdef __cplusplus
}
#endif