# Tiến trình và tham số chiến đấu

Nguồn [Configs/progression.json](../../Configs/progression.json).

Các hệ số số nguyên lưu bằng bp, 10000 = ×1. Bảng chỉ số trong mảng được tra theo thứ tự từ cấp/sao 1 hoặc đột phá 0. Xem [công thức chỉ số và tiến trình](cong-thuc-chi-so.md) và [luật chiến đấu](chien-dau.md).

### `maxLevel`

```json
100
```

### `maxStar`

```json
6
```

### `levelUpGoldPerLevel`

```json
100
```

### `starMultipliers`

```json
[
  10000,
  11000,
  12500,
  14500,
  17000,
  20000
]
```

### `breakMultipliers`

```json
[
  10000,
  11500,
  13000,
  15000
]
```

### `breakLevelCaps`

```json
[
  20,
  40,
  60,
  100
]
```

### `breakCosts`

```json
[
  {
    "gold": 5000,
    "shards": 10
  },
  {
    "gold": 20000,
    "shards": 30
  },
  {
    "gold": 60000,
    "shards": 60
  }
]
```

### `starUpShards`

```json
[
  10,
  20,
  40,
  80,
  120
]
```

### `playerMaxLevel`

```json
30
```

### `playerExpToNext`

```json
[
  100,
  150,
  200,
  250,
  300,
  350,
  400,
  450,
  500,
  550,
  600,
  650,
  700,
  750,
  800,
  850,
  900,
  950,
  1000,
  1050,
  1100,
  1150,
  1200,
  1250,
  1300,
  1350,
  1400,
  1450,
  1500
]
```

### `staminaMax`

```json
60
```

### `staminaRegenSeconds`

```json
300
```

### `newAccount`

```json
{
  "name": "Player",
  "gold": 10000,
  "gem": 1000,
  "stamina": 60,
  "heroIds": [
    1001,
    1002,
    1003
  ],
  "formation": [
    1001,
    1002,
    1003
  ],
  "equipIds": [
    3001
  ]
}
```

### `battle`

```json
{
  "maxRounds": 15,
  "maxRage": 100,
  "rageOnAttack": 25,
  "rageOnHit": 10,
  "defBase": 1000,
  "defFactor": 3,
  "staminaCost": 6,
  "elementMultipliers": [
    {
      "attacker": "Water",
      "defender": "Flame",
      "bp": 12500
    },
    {
      "attacker": "Flame",
      "defender": "Iron",
      "bp": 12500
    },
    {
      "attacker": "Iron",
      "defender": "Water",
      "bp": 12500
    },
    {
      "attacker": "Flame",
      "defender": "Water",
      "bp": 8000
    },
    {
      "attacker": "Iron",
      "defender": "Flame",
      "bp": 8000
    },
    {
      "attacker": "Water",
      "defender": "Iron",
      "bp": 8000
    }
  ]
}
```
