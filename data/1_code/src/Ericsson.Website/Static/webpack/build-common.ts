import webpack, { Configuration } from 'webpack';

export const build = (config: Configuration) => {
  const compiler = webpack(config);
  const isWatch = process.argv.includes('--watch');
  
  if(!isWatch) {
    compiler?.run((err, stats) => {
      if (err) {
        console.error('Build error:', err);
        process.exit(1);
        return;
      }
    
      if (stats?.hasErrors()) {
        console.error('Compilation errors:', stats.toJson().errors);
        process.exit(1);
        return;
      }
    
      console.log(stats?.toString({ colors: true }));
    });
  } else {
    let hash = '';
  
    compiler?.watch({
      aggregateTimeout: 300,
      poll: true,
    }, (err, stats) => {
      if (err) {
        console.error('Build error:', err);
        return;
      }
    
      if (stats?.hasErrors()) {
        console.error('Compilation errors:', stats.toJson().errors);
        return;
      }
  
      if(hash !== stats?.hash) {
        hash = stats?.hash || '';
        console.log(stats?.toString({ colors: true }));
        console.log('\nwaiting for changes...\n');
      }
    });
  }
};
