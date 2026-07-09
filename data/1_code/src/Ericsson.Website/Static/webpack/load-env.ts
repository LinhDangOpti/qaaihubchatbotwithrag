import * as dotenv from 'dotenv';

const envLocalPath = '.env.local';

dotenv.config({ path: [envLocalPath, '.env'] });

export {};