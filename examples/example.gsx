# example.gsx
sprite Heart = "♥"
sprite Coin = "$"

map Demo
    tile "." walk
    tile "#" block
    row "................"
    row "..######........"
    row "..#....#........"
    row "..#..P.#....G..."
    row "..######........"
    row "................"
end

object Player
    health = 100
    money = 0
end

object Goblin
    health = 30
    attack = 5
end

spawn Player at (5,3)
spawn Goblin at (13,3)

hud
    title "HUD"
    "Health: 100"
    "Coins: 0"
end

trigger (13,3) once
    say "You met a goblin!"
    combat Player vs Goblin
end
