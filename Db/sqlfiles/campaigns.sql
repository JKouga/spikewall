DROP TABLE IF EXISTS `sw_campaigns`;

CREATE TABLE
  `sw_campaigns` (
    campaign_type BIGINT NOT NULL DEFAULT 0,
    campaign_content BIGINT NOT NULL DEFAULT 0,
    campaign_sub_content BIGINT NOT NULL DEFAULT 0,
    campaign_start BIGINT NOT NULL,
    campaign_end BIGINT NOT NULL
  )