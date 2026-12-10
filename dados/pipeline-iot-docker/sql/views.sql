CREATE OR REPLACE VIEW avg_temp_por_dispositivo AS
SELECT
    device_id,
    AVG(temperature) AS avg_temp,
    COUNT(*) AS total_leituras
FROM temperature_readings
GROUP BY device_id
ORDER BY avg_temp DESC;

CREATE OR REPLACE VIEW leituras_por_hora AS
SELECT
    EXTRACT(HOUR FROM reading_time)::INT AS hora,
    COUNT(*) AS contagem
FROM temperature_readings
GROUP BY EXTRACT(HOUR FROM reading_time)
ORDER BY hora;

CREATE OR REPLACE VIEW temp_max_min_por_dia AS
SELECT
    DATE(reading_time) AS data,
    MAX(temperature) AS temp_max,
    MIN(temperature) AS temp_min,
    AVG(temperature) AS temp_media
FROM temperature_readings
GROUP BY DATE(reading_time)
ORDER BY data;
