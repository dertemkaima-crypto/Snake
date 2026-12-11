#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Сборка набора текстур по умолчанию для игры "Змейка".

Генерирует PNG-картинки в папку Textures/ рядом с этим скриптом.
В игре эти файлы подхватываются автоматически: если файл есть — рисуется
картинка, если нет — стандартная цветная фигура. Поэтому любой файл можно
заменить своим (той же формы/размера), и игра сразу его использует.

Запуск:
    python3 build_textures.py

Требуется Pillow:
    pip install pillow
"""

import os
from PIL import Image, ImageDraw

SIZE = 64  # размер текстуры в пихелях (квадрат)

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "Textures")
os.makedirs(OUT, exist_ok=True)


def new_image():
    """Прозрачное RGBA-изображение SIZE x SIZE."""
    return Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))


def save(img, name):
    path = os.path.join(OUT, name)
    img.save(path)
    print("  ", name)


def circle(draw, cx, cy, r, fill, outline=None, width=3):
    draw.ellipse([cx - r, cy - r, cx + r, cy + r], fill=fill, outline=outline, width=width)


# ---------------------------------------------------------------------------
# Змейка: голова (с глазами) и тело
# ---------------------------------------------------------------------------
def make_snake_head():
    img = new_image()
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([4, 4, SIZE - 4, SIZE - 4], radius=14, fill=(39, 174, 96, 255),
                        outline=(20, 120, 60, 255), width=3)
    # глаза
    circle(d, 24, 24, 7, (255, 255, 255, 255))
    circle(d, 40, 24, 7, (255, 255, 255, 255))
    circle(d, 24, 24, 3, (0, 0, 0, 255))
    circle(d, 40, 24, 3, (0, 0, 0, 255))
    save(img, "snake_head.png")


def make_snake_body():
    img = new_image()
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([4, 4, SIZE - 4, SIZE - 4], radius=14, fill=(46, 204, 113, 255),
                        outline=(20, 120, 60, 255), width=3)
    # лёгкий блик сверху
    d.rounded_rectangle([10, 10, SIZE - 10, 22], radius=8, fill=(120, 230, 160, 120))
    save(img, "snake_body.png")


# ---------------------------------------------------------------------------
# Яблоко (обычная еда)
# ---------------------------------------------------------------------------
def make_apple():
    img = new_image()
    d = ImageDraw.Draw(img)
    circle(d, 32, 36, 24, (231, 76, 60, 255), outline=(180, 40, 30, 255), width=3)
    d.rectangle([30, 6, 34, 16], fill=(120, 80, 40, 255))     # хвостик
    d.polygon([(34, 8), (48, 4), (36, 16)], fill=(46, 204, 113, 255))  # листик
    circle(d, 24, 28, 5, (255, 255, 255, 120))               # блик
    save(img, "apple.png")


# ---------------------------------------------------------------------------
# Бонусы
# ---------------------------------------------------------------------------
def make_bonus_gold():
    img = new_image()
    d = ImageDraw.Draw(img)
    circle(d, 32, 32, 24, (241, 196, 15, 255), outline=(200, 150, 0, 255), width=3)
    circle(d, 26, 26, 6, (255, 255, 220, 180))               # блик
    save(img, "bonus_gold.png")


def make_bonus_scissors():
    img = new_image()
    d = ImageDraw.Draw(img)
    circle(d, 32, 32, 24, (149, 165, 166, 255), outline=(90, 100, 100, 255), width=3)
    # перекрестие, напоминающее ножницы
    d.line([16, 16, 48, 48], fill=(60, 60, 60, 255), width=5)
    d.line([48, 16, 16, 48], fill=(60, 60, 60, 255), width=5)
    save(img, "bonus_scissors.png")


def make_bonus_freeze():
    img = new_image()
    d = ImageDraw.Draw(img)
    circle(d, 32, 32, 24, (174, 214, 241, 255), outline=(100, 160, 210, 255), width=3)
    # снежинка
    for a in range(0, 180, 60):
        import math
        rad = math.radians(a)
        dx, dy = math.cos(rad) * 18, math.sin(rad) * 18
        d.line([32 - dx, 32 - dy, 32 + dx, 32 + dy], fill=(255, 255, 255, 255), width=4)
    save(img, "bonus_freeze.png")


def make_bonus_ghost():
    img = new_image()
    d = ImageDraw.Draw(img)
    circle(d, 32, 32, 24, (155, 89, 182, 200), outline=(110, 50, 140, 255), width=3)
    circle(d, 26, 28, 4, (255, 255, 255, 255))
    circle(d, 38, 28, 4, (255, 255, 255, 255))
    save(img, "bonus_ghost.png")


# ---------------------------------------------------------------------------
# Препятствия и порталы
# ---------------------------------------------------------------------------
def make_obstacle():
    img = new_image()
    d = ImageDraw.Draw(img)
    d.rectangle([3, 3, SIZE - 4, SIZE - 4], fill=(120, 120, 128, 255), outline=(70, 70, 78, 255), width=3)
    # кирпичный шов
    d.line([3, 32, SIZE - 4, 32], fill=(70, 70, 78, 255), width=2)
    d.line([32, 3, 32, 32], fill=(70, 70, 78, 255), width=2)
    d.line([16, 32, 16, SIZE - 4], fill=(70, 70, 78, 255), width=2)
    d.line([48, 32, 48, SIZE - 4], fill=(70, 70, 78, 255), width=2)
    save(img, "obstacle.png")


def make_portal():
    img = new_image()
    d = ImageDraw.Draw(img)
    circle(d, 32, 32, 24, None, outline=(155, 89, 182, 255), width=10)
    circle(d, 32, 32, 13, (200, 140, 230, 160))
    save(img, "portal.png")


def main():
    print("Генерация текстур в", OUT)
    make_snake_head()
    make_snake_body()
    make_apple()
    make_bonus_gold()
    make_bonus_scissors()
    make_bonus_freeze()
    make_bonus_ghost()
    make_obstacle()
    make_portal()
    print("Готово. Замените любой файл своим, чтобы изменить вид объекта.")


if __name__ == "__main__":
    main()
