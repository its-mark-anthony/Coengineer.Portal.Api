do $$
begin
  -- Create currencies data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'currencies')) then

    insert into currencies (id, code, num_code, symbol)
    values('653ccb2b-f06a-444f-84ef-75392af9d45c', 'AUD', '036', '$'),
          ('18ecb08b-fb8b-4538-9123-fdc5f414794b', 'GBP', '826', '£'),
          ('2c7057df-f0ba-4af0-a9ea-2480a8cf7cad', 'USD', '840', '$')
    on conflict (id) do update
    set code = excluded.code,
      num_code = excluded.num_code,
      symbol = excluded.symbol;
  end if;
end
$$