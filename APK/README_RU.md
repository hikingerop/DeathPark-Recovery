# Исходные APK Death Park (com.eg.deathpark)

| Сборка | Unity | Размер | SHA-256 |
|---|---|---|---|
| 209 | 6000.0.66f2 | 160 462 819 байт | de9e3112821f3a68c3fad6b37cc55abdea93d285154c667dbba453e74a1ecdcb |
| 227 | 6000.0.85f2 | 181 964 935 байт | 92b846a46dcdf39a846068a91fe5a605b22e98f0bbc3c99b97b1e9e495a68dc9 |

Восстановление проекта велось по сборке **209**. Сборка 227 новее: в ней те же 12 сцен, но изменён код (добавлены SDK отзывов, покупок, уведомлений, RuStore).

GitHub не принимает файлы больше 100 МБ, поэтому APK разбиты на части по 90 МБ. Склеить и проверить:

```bash
cat com.eg.deathpark_209_rs.apk.part* > com.eg.deathpark_209_rs.apk
cat com.eg.deathpark_227_rs.apk.part* > com.eg.deathpark_227_rs.apk
sha256sum -c SHA256SUMS_full.txt
```

Windows (cmd): `copy /b com.eg.deathpark_227_rs.apk.part00+com.eg.deathpark_227_rs.apk.part01 com.eg.deathpark_227_rs.apk`
