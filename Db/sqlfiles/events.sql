DROP TABLE IF EXISTS `sw_events`;

CREATE TABLE
  `sw_events` (
    event_id BIGINT NOT NULL DEFAULT 0,
    event_type BIGINT UNSIGNED NOT NULL,
    event_start BIGINT UNSIGNED NOT NULL,
    event_end BIGINT UNSIGNED NOT NULL,
    event_close BIGINT UNSIGNED NOT NULL
  )